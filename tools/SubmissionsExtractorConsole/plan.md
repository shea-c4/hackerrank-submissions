# Plan: Live Retrieval of HackerRank Submissions

> **Note:** Per the user's request, this plan will be copied to
> `g:\src\hackerrank-submissions\tools\SubmissionsExtractorConsole\plan.md` (alongside
> Program.cs) as the first implementation step once plan mode is exited — plan mode does
> not permit writing outside the session workspace.

## Problem

`SubmissionsExtractorConsole` currently only reads submissions from a local export file
(`.json` / `.json.gz`). We want to add a **live mode** that retrieves submissions directly
from <https://www.hackerrank.com/submissions/all>, while **fully preserving** the existing
export-file behavior.

## Current State

Project files (`tools/SubmissionsExtractorConsole/`):

| File | Role |
|---|---|
| `Program.cs` | System.CommandLine entry point; required positional `export` argument; options `--all`, `--whatif`, `--submissions-dir`; wires `SubmissionWriter` |
| `ISubmissionSource.cs` | `Submission` record + `ISubmissionSource` interface — explicitly designed for future live API integration |
| `ExportSubmissionSource.cs` | Reads `.json`/`.json.gz` exports, maps `RawSubmission` → `Submission` |
| `SubmissionWriter.cs`, `LanguageMap.cs`, `ProjectScaffold.cs`, `SubmissionNaming.cs` | Downstream pipeline (unchanged) |
| `SubmissionsExtractorConsole.csproj` | net10.0; only dependency: `System.CommandLine` 2.0.0 |
| `README.md` | Documents behavior rules that must be maintained |

The `ISubmissionSource` abstraction means a new `LiveSubmissionSource` can slot in without
touching the writer pipeline.

## Design Decisions (confirmed with user)

1. **Auth**: extract the HackerRank session cookie automatically from the local browser
   (Chrome/Edge cookie DB + DPAPI decryption).
2. **CLI**: a `--url` parameter specifying the submissions URL; **mutually exclusive** with
   the export file argument — exactly one must be specified, not both.
3. **Scope**: a `--pages` parameter, default `10`; the value `all` means fetch all pages.

## Data Source Decision: JSON API (primary) vs HTML scraping (fallback)

**Decision: use the authenticated JSON API as the primary data source.**

Evidence gathered from HackerRank's own client bundles:

- The submissions page is a React app. Its `hackerrank_r_community` chunk contains a
  `loadAllSubmissions` action that calls
  `ajaxGetWithToken({ url: <url-builder>("getSubmissions"), query: { offset, limit }, ... })`
  and consumes the response as `{ models: [...], total: N }`.
- The route handler builds the query as
  `{ offset: (pageNo - 1) * SUBMISSIONS_PER_PAGE, limit: SUBMISSIONS_PER_PAGE }`.
- So the page itself loads submissions via an **authenticated AJAX GET** returning JSON —
  not by scraping HTML.

**Primary approach — JSON API:**

- `GET` to the endpoint built from the `getSubmissions` URL key, with query params
  `offset` and `limit`, authenticated with the HackerRank session cookie (+ CSRF token
  header, as `ajaxGetWithToken` does).
- Response shape: `{ models: [ ...submissions ], total: N }`.
- Pagination: `offset = (page - 1) * limit`, `limit = SUBMISSIONS_PER_PAGE`.

**Remaining unknowns (resolved at implementation time, step 3 below):**

- The exact endpoint URL string for the `getSubmissions` key (defined in a shared webpack
  module not yet located). Confirm via browser DevTools (Network tab, filter `getSubmissions`
  or `submissions`) or a one-time authenticated probe.
- The exact per-submission field names inside `models[]` items.
- The numeric value of `SUBMISSIONS_PER_PAGE` (likely 10 or 20).

**Fallback — HTML scraping (documented, not primary):**

- `https://www.hackerrank.com/submissions/all/data?page=N` returns a full server-rendered
  HTML page (~518 KB). It embeds
  `<script type="application/json" id="initialData">` — URL-encoded JSON holding the React
  app state, including `allSubmissions.submissions.{ total, submissions[] }` (empty when
  logged out). Parse pattern: `JSON.parse(decodeURI(el.innerHTML))`.
- This fallback is heavier (full HTML per page), more fragile, and slower; it is only a
  safety net if the JSON API proves inaccessible.

## Approach

### 0. Copy this plan alongside Program.cs

Write this document to `tools/SubmissionsExtractorConsole/plan.md` as the first step.

### 1. `Program.cs` — CLI changes

- Make the `export` positional argument **optional**.
- Add `--url <uri>` (the submissions URL) and `--pages <value>` (default `10`; accepts an
  integer or the literal `all`).
- Enforce mutual exclusivity: exactly one of `export` / `--url` must be given; otherwise
  print a clear error and exit non-zero.
- Select `LiveSubmissionSource` when `--url` is used, `ExportSubmissionSource` otherwise.
- `--all`, `--whatif`, `--submissions-dir` apply to both modes unchanged.

### 2. New `LiveSubmissionSource` (implements `ISubmissionSource`)

- `DisplayName` = `"HackerRank live"`.
- `GetSubmissionsAsync`:
  1. Obtain the session cookie via `BrowserCookieProvider`.
  2. Build an `HttpClient` with the cookie header, a browser-like `User-Agent`, and the
     CSRF token header required by `ajaxGetWithToken`.
  3. Call the JSON API endpoint (confirmed in step 3) with
     `offset = (page - 1) * limit`, `limit = SUBMISSIONS_PER_PAGE`, for pages `1..N`
     (N from `--pages`; in `all` mode, stop early when `offset >= total`).
  4. Parse the `{ models, total }` response and map each `models[]` entry to a `Submission`
     record (field names confirmed at implementation time).
  5. Polite delay between page requests; bounded retries on transient failures.
  6. If the JSON API is unavailable, fall back to the `initialData` HTML-embedded JSON
     parsing described in the Data Source Decision section.

### 3. New `BrowserCookieProvider` helper

- Locate the Chrome/Edge `Cookies` SQLite DB (per-user profile paths).
- Read the HackerRank cookie row(s).
- Decrypt via DPAPI (`CryptUnprotectData` P/Invoke) + the `os_crypt` AES-GCM key from
  `Local State` (Chrome v10+/v20 scheme).
- Likely new dependency: `Microsoft.Data.Sqlite` (plus P/Invoke for DPAPI/AES).
- Graceful failure: if no cookie is found or decryption fails, exit with a clear
  "not authenticated / log in to HackerRank in your browser" message.

### 4. Preserve existing behavior

- The export-file path and every README rule stay unchanged: score < 1.0 excluded unless
  `--all`; C# attempt foldering; name sanitization; duplicate `_1`/`_2` suffixes; identical
  body skip; non-C# loose files; sibling `.Tests` project; `Submissions.sln` update.

### 5. Docs & tests

- Update `README.md` with live-mode usage (`--url`, `--pages`, browser cookie auth
  requirement, examples).
- Extend `tools/Test-SubmissionsExtractorConsole.ps1` with a guarded live-mode smoke test
  (skipped when no browser session is available).

## Risks / Open Questions

- **Exact JSON API endpoint URL + `models[]` field names unknown** — the primary
  implementation-time unknown; confirm with a real logged-in session (DevTools Network tab
  or a one-time authenticated probe) before finalizing the parser.
- **Cookie extraction fragility** — browser versions rotate key schemes; Firefox is out of
  scope.
- **Rate limiting / anti-bot** — keep page counts bounded and add polite delays.

## Todos

1. **modify-program-cli** — Make `export` optional; add `--url` and `--pages`; enforce
   mutual exclusivity; select the source implementation. *(depends on 4)*
2. **implement-browser-cookie-provider** — Chrome/Edge cookie DB lookup + DPAPI/AES
   decryption; graceful failure.
3. **confirm-authenticated-payload** — With a real logged-in session, confirm the exact
   JSON API endpoint URL (the `getSubmissions` URL key), the per-submission field names
   inside `models[]`, and the numeric value of `SUBMISSIONS_PER_PAGE`.
4. **implement-live-submission-source** — `LiveSubmissionSource` implementing
   `ISubmissionSource`; page fetching, `initialData` parsing, mapping. *(depends on 2, 3)*
5. **update-readme** — Document live-mode usage. *(depends on 1)*
6. **add-tests** — Extend the test script; guarded live-mode smoke test. *(depends on 4)*
7. **verify-export-unchanged** — Run existing `--whatif` scenarios to confirm export-file
   mode behavior is fully preserved. *(depends on 1)*