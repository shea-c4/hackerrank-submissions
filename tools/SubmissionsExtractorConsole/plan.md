# Plan: Live Retrieval of HackerRank Submissions

## Contents

- [Problem](#problem)
- [Current State](#current-state)
- [Design Decisions (confirmed with user)](#design-decisions-confirmed-with-user)
- [Data Source: JSON API (confirmed by capture)](#data-source-json-api-confirmed-by-capture)
- [Field mapping](#field-mapping)
- [Approach](#approach)
  - [1. `Program.cs` — CLI changes](#1-programcs--cli-changes)
  - [2. New `LiveSubmissionSource` (implements `ISubmissionSource`)](#2-new-livesubmissionsource-implements-isubmissionsource)
  - [3. New `WebView2CookieProvider` helper](#3-new-webview2cookieprovider-helper)
  - [4. Preserve existing behavior](#4-preserve-existing-behavior)
  - [5. Docs & tests](#5-docs--tests)
- [Risks / Open Questions](#risks--open-questions)
- [Todos](#todos)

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

1. **Auth**: obtain the HackerRank session cookie through an embedded **WebView2** window
   (Chromium, reuses the Edge runtime). The window navigates to the submissions page; if the
   user is not logged in they log in there, and the cookie is read in-process via
   `CookieManager.GetCookiesAsync` — no cookie-database scraping, no DPAPI, no app-bound
   (`v20`) decryption, no file-lock handling. `--cookie-file` is the fallback for headless or
   scripted runs.
2. **CLI**: a `--url` parameter specifying the submissions list endpoint; **mutually
   exclusive** with the export file argument — exactly one must be specified, not both.
3. **Scope**: a `--pages` parameter, default `10`; the value `all` means fetch all pages.

## Data Source: JSON API (confirmed by capture)

The authenticated JSON API is the data source. **HTML scraping is dropped** — the
`initialData` embed stays research notes only; a fallback would turn a bad API URL into an
empty success.

Two endpoints were captured from a logged-in session and are saved in this directory:

- **List**: `GET https://www.hackerrank.com/rest/contests/master/submissions?offset=N&limit=10`
  → `{ models: [...], total: 330 }` — captured in [capture-list-submissions.json](./capture-list-submissions.json)
  (100 rows, offsets 0–90).
- **Detail**: `GET https://www.hackerrank.com/rest/contests/{contest}/challenges/{slug}/submissions/{id}`
  → `{ model: {...} }` — captured in [capture-detail-submission.json](./capture-detail-submission.json)
  (100 rows, all with non-empty `code`).

All former unknowns are now resolved:

- Endpoint URLs: confirmed above. The list URL is what `--url` takes.
- `SUBMISSIONS_PER_PAGE` = `10` (the captured query uses `limit=10`).
- Field names: confirmed by capture; see the Field mapping section.

## Field mapping

The list row carries identity (`id`, `challenge.name`, `challenge.slug`, `language`,
`status`, `created_at`); the detail row carries the full source and the export-scale score.
The client fetches the detail for every list row before mapping.

| `Submission` | Source | Notes |
|---|---|---|
| `Name` | detail `name` | Display name (e.g. `Ice Cream Parlor`), the same text the export stores in `challenge`. |
| `Language` | detail `language` | A `LanguageMap` key such as `csharp`. |
| `Code` | detail `code` | Full source. A row whose detail `model` is missing or has no `code` is a **hard error**, not a skipped row. |
| `Score` | detail `score` | A **string** already on the 0–1 fraction scale (e.g. `"1.0"`). Parse it; do **not** divide by 100. The list `score` and detail `display_score` are 0–100 points — never use them as the fraction. |
| `Contest` | — | Neither endpoint carries a contest display name. Use an empty string and surface that in the run log. |

Ordering and filtering:

- The API returns rows **newest-first**. Sort by the detail `created_at` (ISO string)
  **ascending** so the oldest body is the unsuffixed folder, matching an export that lists
  older attempts first. If a timestamp is missing, keep API order and print
  `Order: API order`.
- Extract **all statuses** (the capture shows Accepted, Wrong Answer, Abort Called,
  Terminated due to timeout, Compilation error). The existing `Score < 1.0` filter in
  `Program` handles exclusion unless `--all`.

## Approach

### 1. `Program.cs` — CLI changes

- Change the `export` argument arity from `ArgumentArity.ExactlyOne` to
  `ArgumentArity.ZeroOrOne`; read it with `GetValue` instead of `GetRequiredValue`.
- Add `--url <uri>` (the list endpoint) and `--pages <value>` (default `10`).
- `--pages` must be a **string option**, not an `int` option: the literal `all` fails int
  parsing. Validate after parse: `all` (case-insensitive) or a positive integer; `0`,
  negative, or any other word exits `1`.
- Enforce mutual exclusivity manually after parse: exactly one of `export` / `--url`;
  zero or both exits `1` with a one-line message.
- Select `LiveSubmissionSource` when `--url` is used, `ExportSubmissionSource` otherwise.
- `--all`, `--whatif`, `--submissions-dir` apply to both modes unchanged. `--whatif` still
  performs the live fetch, then lets `SubmissionWriter` print actions and write nothing.
- Widen the `RunAsync` catch filter: it currently covers only
  `FileNotFoundException`, `IOException`, `JsonException`, `InvalidDataException`, and
  `UnauthorizedAccessException`. Add `HttpRequestException`, `TaskCanceledException`, and
  `WebView2`-related failures (or wrap live failures in a dedicated exception type) so
  live-mode failures print the message and exit `1` instead of crashing.

### 2. New `LiveSubmissionSource` (implements `ISubmissionSource`)

- `DisplayName` = `"HackerRank live"`.
- Validate `--url` before any network or browser work: must be `https`, host must be
  `hackerrank.com` or `www.hackerrank.com`, path must match
  `/rest/contests/{contest}/submissions`, and no query string is allowed. Anything else
  exits `1`. `https://www.hackerrank.com/submissions/all` fails that check.
- `GetSubmissionsAsync`:
  1. Obtain the session cookie via `WebView2CookieProvider` (or `--cookie-file`).
  2. Build an `HttpClient` with the cookie header, a browser-like `User-Agent`, and the
     CSRF token header required by `ajaxGetWithToken`.
  3. Page the list endpoint with `offset = (page - 1) * limit`, `limit = 10`, for pages
     `1..N` (N from `--pages`; in `all` mode, stop early when `offset >= total`). Note
     `--pages 10` fetches only 100 of the 330 captured rows — a bounded run is a
     successful prefix.
  4. For each list row, GET the derived detail URL
     `{origin}/rest/contests/{contest}/challenges/{slug}/submissions/{id}` and attach that
     body before mapping.
  5. Map via a pure function, `LiveSubmissionMapper.Map(JsonElement)`, so tests pass a
     saved payload and never open a socket. Inject `HttpMessageHandler` into the client so
     tests replay fixture bytes.
  6. Throttle: wait 250 ms between **all** requests, including the per-row detail fetches
     (a full `all` run is ~330 detail requests plus list pages). Honor
     `CancellationToken`.
  7. Retry policy: retry `429` and `5xx` up to 3 times with waits of 0.5 s, 1 s, 2 s. Do
     not retry `401`, `403`, or `404`.
  8. **All-or-nothing**: return from `GetSubmissionsAsync` only after every requested page
     has been mapped. On failure, throw — do not return a short list. `Program` fetches
     the entire list before the write loop, so a short list would silently produce a
     partial tree and still exit `0`.
  9. Print `Fetched {count} of {total}` before the writer runs. An HTTP 200 with
     `total` of `0` is a real empty account: exit `0`.

### 3. New `WebView2CookieProvider` helper

- New dependency: `Microsoft.Web.WebView2` (the WinUI/Win32 WebView2 control; reuses the
  installed Edge runtime, so no bundled browser).
- Use a **dedicated, persistent** `UserDataFolder` (e.g.
  `%LOCALAPPDATA%\SubmissionsExtractorConsole\WebView2`) so the HackerRank login survives
  between runs — the user logs in once, not every time.
- Create a `CoreWebView2Environment`, then a `CoreWebView2` controller hosted in a hidden or
  minimal window. Navigate to `https://www.hackerrank.com/submissions/all`.
- Wait for navigation to complete. Detect authentication:
  - If the page shows a logged-in state (e.g. the submissions list renders, or a known
    logged-in cookie such as `hackerrank_r_app` / session cookie is present), proceed.
  - If not logged in, **show the window** so the user can log in, and wait (with a timeout
    and `CancellationToken`) until the logged-in state appears or the user closes the window.
- Read cookies in-process: `CookieManager.GetCookiesAsync("https://www.hackerrank.com")`.
  These are already decrypted by the browser — no DPAPI, no `v20`, no DB lock.
- Collect the cookies whose host is `hackerrank.com` or `.hackerrank.com` and build one
  `Cookie` header. Never log the header value.
- Dispose the WebView2 environment and delete nothing from the user's real browser profile
  (we never touch it).
- `--cookie-file <path>`: a text file containing only the `Cookie` header value. When set,
  skip WebView2 entirely. It is an auth override for `--url`, not a third submission source;
  `--cookie-file` without `--url` exits `1`.
- Graceful failure: if WebView2 cannot start (no Edge runtime), or no HackerRank cookie is
  present after login, exit `1` with:
  `Not authenticated. Log in to HackerRank in the window that opens, or pass --cookie-file with the Cookie header from a logged-in request.`

### 4. Preserve existing behavior

- The export-file path and every README rule stay unchanged: score < 1.0 excluded unless
  `--all`; C# attempt foldering; name sanitization; duplicate `_1`/`_2` suffixes; identical
  body skip; non-C# loose files; sibling `.Tests` project; `Submissions.sln` update.
- The live source returns every fetched row, including scores below `1.0`; score filtering
  stays in `Program`.

### 5. Docs & tests

- Update `README.md` with live-mode usage (`--url`, `--pages`, browser cookie auth
  requirement, `--cookie-file`, examples). State that `--whatif` contacts HackerRank and
  writes nothing.
- Add `tools/SubmissionsExtractorConsole.Tests` as an xunit project targeting `net10.0`.
  Do not add it, or the console project, to `Submissions.sln`.
- Fixtures live in `tools/SubmissionsExtractorConsole/fixtures/`: small **sanitized,
  invented** JSON files using the captured field names — not a dump of the account, and not
  the raw capture files.
- Cover:
  - mapper: display name, `csharp`, full source, score `"1.0"` string parses to `1.0`
    (no `/100`), empty contest
  - mapper: missing detail `model` or missing `code` throws
  - page loop: two fixture list pages, `total` equal to both, each row joined to a fixture
    detail body; `--pages all` returns both; `--pages 1` returns the first
  - detail URL for contest `master`, slug `mini-max-sum`, and id `42` is
    `/rest/contests/master/challenges/mini-max-sum/submissions/42`
  - a second-page `500` throws and the caller receives no list
  - CLI: export alone still parses; `--url` with the list URL parses; the React page URL
    fails; neither and both fail; `--pages all`, `--pages 2`, and `--pages 0` behave as
    above
  - `WebView2CookieProvider` is not unit-tested against a live browser (it requires a GUI and
    the Edge runtime); instead test the cookie-header builder as a pure function over a list
    of `(host, name, value)` tuples, and cover the `--cookie-file` parse path.
- Extend `tools/Test-SubmissionsExtractorConsole.ps1` only for the export path. Run the
  existing script after the CLI change and confirm the sample what-if and temp extract
  still match. Do not point that script at a live URL. A live smoke run, when someone
  wants one, uses `--whatif` and `--submissions-dir` on a temp folder.

## Risks / Open Questions

- **WebView2 availability** — requires the Edge runtime to be installed (present on virtually
  all current Windows). If it is missing, or the environment fails to start, the provider
  exits `1` and points the user to `--cookie-file`. The login window is interactive, so a
  headless/CI run must use `--cookie-file`.
- **Runtime** — a full `--pages all` run is ~330 detail requests plus list pages at 250 ms
  each; minutes, not seconds.
- **All-or-nothing fetch** — one failed detail request fails the whole run by design; the
  retry policy covers transient failures, but a persistent failure means re-running.
- **Export ordering assumption unverified** — sorting ascending assumes the export lists
  older attempts first; confirm against a real export before relying on folder suffixes.

## Todos

1. **add-mapper** — `LiveSubmissionMapper.Map(JsonElement)` per the Field mapping table,
   plus fixture tests.
2. **implement-webview2-cookie-provider** — `WebView2CookieProvider`: persistent
   `UserDataFolder`, navigate to the submissions page, prompt for login if needed, read
   cookies via `CookieManager.GetCookiesAsync`, build the `Cookie` header; `--cookie-file`
   override; graceful failure. Add the `Microsoft.Web.WebView2` dependency.
3. **implement-live-submission-source** — `LiveSubmissionSource` implementing
   `ISubmissionSource`: URL validation, page loop, detail fetches, throttling, retries,
   all-or-nothing mapping. *(depends on 1, 2)*
4. **modify-program-cli** — Make `export` optional; add `--url` and `--pages`; enforce
   mutual exclusivity; widen the catch filter; select the source implementation.
5. **update-readme** — Document live-mode usage. *(depends on 4)*
6. **add-tests** — Test project, fixtures, and the cases listed above. *(depends on 3)*
7. **verify-export-unchanged** — Run existing `--whatif` scenarios to confirm export-file
   mode behavior is fully preserved. *(depends on 4)*