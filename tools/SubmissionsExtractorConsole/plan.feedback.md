# How I would add live HackerRank retrieval

This is an implementation plan for the goal in `plan.md`: a live mode that reads the account's submissions into the existing writer, while the export-file path stays as it is. `plan.md` is unchanged.

The React page is `https://www.hackerrank.com/submissions/all`. The list data comes from a different URL, `https://www.hackerrank.com/rest/contests/master/submissions`. Live mode's flag is that list endpoint.

The live source must produce the same `Submission` values the export produces.
`ExportSubmissionSource` fills `Name`, `Language`, `Code`, `Score`, and `Contest`
from `challenge`, `language`, `code`, `score`, and `contest`. Folder names,
language recognition, the score filter, and identical-body skips all use those
fields. A live row that uses a slug, a different score scale, or no source text
will not line up with folders already extracted from an export.

## Outcome

- `dotnet run -- ..\sample-hackerrank-submissions-export.json` behaves as it does today.
- `dotnet run -- --endpoint-url https://www.hackerrank.com/rest/contests/master/submissions` fetches that account's submissions and runs them through `SubmissionWriter`.
- `--pages` defaults to `10`. `--pages all` fetches every page. Any other use of `--pages` is a positive integer.
- Exactly one of the export path and `--endpoint-url` is present. Zero or both exits `1` with a one-line message.
- `--all`, `--whatif`, and `--submissions-dir` keep their current meanings in both modes.
- Score filtering stays in `Program`. The live source returns every fetched row, including scores below `1.0`.
- Auth is the browser session cookie. `--cookie-file` is an override when Chrome or Edge app-bound decryption fails.
- HTML scraping is not part of this work.

## Seams

Add three types next to the existing source. Keep `SubmissionWriter` unaware of HTTP.

| Type | Responsibility |
|---|---|
| `BrowserCookieProvider` | Copy the Chrome or Edge cookie database, decrypt HackerRank cookies, return a `Cookie` header value. |
| `HackerrankSubmissionClient` | GET `--endpoint-url` with the cookie and CSRF headers. For each list row, GET the derived source URL. Return the joined JSON. |
| `LiveSubmissionSource` | Implements `ISubmissionSource`. Calls the client, maps JSON to `Submission`, returns the full list or throws. |

`DisplayName` is `HackerRank live`.

Map in a pure function, `LiveSubmissionMapper.Map(JsonElement)`, so tests pass a saved payload and never open a socket.

Inject `HttpMessageHandler` into the client. Tests pass a handler that replays fixture bytes.

## 1. Confirm one logged-in response before writing the parser

Do this first, with a browser that is already logged in. It is a capture, not a guess.

1. Open `https://www.hackerrank.com/submissions/all`.
2. In DevTools, confirm the list XHR is `GET https://www.hackerrank.com/rest/contests/master/submissions?offset=0&limit=10`. The current `hackerrank_r_app` bundle builds that URL from the `getSubmissions` key (`rest/contests/::slug=master/submissions`) and sets `SUBMISSIONS_PER_PAGE` to `10`.
3. Save, under `tools/SubmissionsExtractorConsole/fixtures/` and gitignore the file if it contains source you do not want committed:
   - the list request URL, query (`offset`, `limit`), and response status
   - the CSRF header name and where its value came from (cookie name, meta tag, or a field on the HTML page)
   - one redacted list body with `total` and a single `models[]` element
   - one source response for that row
   - the cookie names sent on those requests (names only)

The submissions table reads `id`, `language`, `status`, `score`, and `challenge.name` / `challenge.slug` from each list element. Full source is a second call. The bundle's `getSubmissionDetail` template is `rest/contests/master/challenges/::challengeSlug/submissions/::submissionId`, so the client derives:

`https://www.hackerrank.com/rest/contests/master/challenges/{slug}/submissions/{id}`

The contest slug comes from `--endpoint-url` (`/rest/contests/{contest}/submissions`). `--pages` still counts list pages. The source request is part of mapping one row, and a row without source is an error, not a skipped row. There is no separate flag for the source URL.

The mapper accepts a page only when each kept field is present:

| `Submission` | Required JSON meaning |
|---|---|
| `Name` | Challenge display name, the same text the export stores in `challenge` (`Mini-Max Sum`, not `mini-max-sum`). |
| `Language` | A `LanguageMap` key such as `csharp` or `python3`. |
| `Code` | Full source, the same text the export stores in `code`. |
| `Score` | Fraction on the export scale. `1.0` is full credit. Divide a `0`–`100` value by `100` once, in the mapper, and cover that with a fixture. |
| `Contest` | Contest name. Use an empty string when the payload has none, and surface that in the run log. |

The client sends `limit=10` unless the captured list query uses another limit. Also record a timestamp field if one exists.

Check the mapping against a challenge that already exists in `Submissions/`. The sanitized identifier must equal the existing folder name. `Mini-Max Sum` must become `Mini_MaxSum`.

## 2. Session cookie

Default auth reads Chrome, then Edge, for the current Windows user.

Paths:

- Chrome: `%LOCALAPPDATA%\Google\Chrome\User Data`
- Edge: `%LOCALAPPDATA%\Microsoft\Edge\User Data`
- Key blob: `Local State`, property `os_crypt.encrypted_key`
- Database: `<profile>\Network\Cookies` (the current location). Fall back to `<profile>\Cookies` when `Network\Cookies` is absent.
- Profiles: `Default` and every `Profile *` directory.

Chrome locks the live database. Copy `Cookies`, and the sibling `-wal` and `-shm` files when they exist, to a temp directory. Open the copy with `Mode=ReadOnly`. Delete the copies before returning, including on failure. Use `Microsoft.Data.Sqlite`.

Decrypt by prefix:

- `v10`: strip the `DPAPI` prefix from `encrypted_key`, unprotect with `ProtectedData.Unprotect` for the current user, then AES-GCM. The nonce is the 12 bytes after `v10`. The tag is the last 16 bytes.
- `v20`: app-bound encryption. DPAPI on that key fails in this process. Try the browser `IElevator` COM service for that browser (`Google\\Chrome`, `Microsoft\\Edge`). Treat COM failure as a hard auth failure with the message below.
- Any other prefix: hard failure. Do not send the still-encrypted value.

Collect every cookie whose host is `hackerrank.com` or `.hackerrank.com`. When more than one profile has such cookies, use the profile whose matching cookies have the latest expiry. Build one `Cookie` header. Do not write the header, the key, or the database copy to the log.

When decryption fails, or no HackerRank cookie exists, exit `1` with:

`Not authenticated. Log in to HackerRank in Chrome or Edge, or pass --cookie-file with the Cookie header from a logged-in request.`

`--cookie-file` is a text file containing only that header value. When it is set, skip the browser database. It is an auth override for `--endpoint-url`, not a third submission source.

## 3. HTTP

`--endpoint-url` is the list path without a query string:

`https://www.hackerrank.com/rest/contests/master/submissions`

1. If the capture shows the CSRF token on the HTML page, `GET https://www.hackerrank.com/submissions/all` on the same host with the cookie header and a browser `User-Agent`, and read the token. That page URL is fixed inside the client. It is not a CLI flag. If the token is already a cookie, skip this request.
2. `GET --endpoint-url` with `offset = (page - 1) * limit`, `limit = 10`, the cookie, and the CSRF header. Page numbers start at 1.
3. For each `models[]` element, `GET {origin}/rest/contests/{contest}/challenges/{slug}/submissions/{id}` and attach that body before mapping. `{contest}` is the slug in `--endpoint-url`.
4. Read `total` from the first list response. For `--pages N`, request at most `N` list pages and stop early when `offset >= total`. For `--pages all`, stop when `offset >= total`.
5. Wait 250 ms between list-page requests. Honor `CancellationToken`.
6. Retry a `429` or `5xx` up to 3 times, with waits of 0.5 s, 1 s, and 2 s. Do not retry `401`, `403`, or `404`.

`--endpoint-url` must be `https`, the host must be `hackerrank.com` or `www.hackerrank.com`, and the path must match `/rest/contests/{contest}/submissions` with no query string. Anything else exits `1` before a browser read. A value of `https://www.hackerrank.com/submissions/all` fails that check.

`--whatif` still performs this fetch, then lets `SubmissionWriter` print actions and write nothing. The dry run must not print secrets.

Return from `GetSubmissionsAsync` only after every requested page has been mapped. On failure, throw. Do not return a short list. `Program` already writes as it enumerates, so a short list would create a partial tree and still exit `0`.

After a successful fetch, sort by the captured timestamp ascending when that field exists, so the oldest body is the unsuffixed folder. That matches an export that lists older attempts first. When the payload has no timestamp, keep API order and print `Order: API order`.

Print `Fetched {count} of {total}` before the writer runs. A bounded `--pages` run that stops early is a successful prefix, and the line makes that visible.

## 4. Failures

Exit `1` and write no files when:

- the export path and `--endpoint-url` are both missing or both present
- `--pages` is `0`, negative, or any word other than `all` (case-insensitive)
- `--endpoint-url` is not `https://<hackerrank-host>/rest/contests/{contest}/submissions` with no query string
- the cookie provider fails and `--cookie-file` was not given
- the response is `401` or `403`
- the JSON has no `models` array, or a row is missing name, language, or source
- `total` is greater than `0` and zero rows were mapped
- a later page fails

An HTTP 200 with a well-formed empty account (`total` of `0`) exits `0`. That is a real empty account, not a parse failure.

Catch the live exceptions in the same `RunAsync` catch that today prints the message and returns `1`. Leave the export catch list as it is for file and JSON errors.

## 5. CLI

In `Program.cs`:

- Change the `export` argument arity from exactly one to zero or one.
- Add `--endpoint-url <uri>`. The live value is `https://www.hackerrank.com/rest/contests/master/submissions`.
- Add `--pages <value>` with default `10`.
- Add `--cookie-file <path>`, used only with `--endpoint-url`.
- After parse, require exactly one of export and `--endpoint-url`.
- Construct `ExportSubmissionSource` or `LiveSubmissionSource`. The rest of `RunAsync` stays shared.

`--cookie-file` without `--endpoint-url` exits `1`.

## 6. Docs

Update `tools/SubmissionsExtractorConsole/README.md` with one live example from this directory:

```powershell
dotnet run -- --endpoint-url https://www.hackerrank.com/rest/contests/master/submissions --pages 10 --whatif --submissions-dir C:\temp\SubmissionsLive
```

State that `--endpoint-url` is the JSON list endpoint, that each row's source is fetched from `/rest/contests/master/challenges/{slug}/submissions/{id}`, and that `https://www.hackerrank.com/submissions/all` is the page in the browser. State that the default is 10 pages, that `all` fetches every page, that Chrome or Edge must be logged in, and that `--cookie-file` replaces browser decryption. State that `--whatif` contacts HackerRank and writes nothing.

## 7. Tests

Add `tools/SubmissionsExtractorConsole.Tests` as an xunit project targeting `net10.0`. Do not add it, or the console project, to `Submissions.sln`.

Fixtures are small invented JSON files checked in with the field names from the capture. They are not a dump of the account.

Cover:

- mapper: display name, `csharp`, full source, score `1.0`, contest
- mapper: a `0`–`100` score becomes `1.0` when the capture showed that scale
- mapper: missing source throws
- page loop: two fixture list pages, `total` equal to both, each row joined to a fixture source body; `--pages all` returns both; `--pages 1` returns the first
- source URL for contest `master`, slug `mini-max-sum`, and id `42` is `/rest/contests/master/challenges/mini-max-sum/submissions/42`
- a second-page `500` throws and the caller receives no list
- CLI: export alone still parses; `--endpoint-url` with the list URL parses; the React page URL fails; neither and both fail; `--pages all`, `--pages 2`, and `--pages 0` behave as above
- `v10` blob decrypts with a test AES key and a stand-in for the DPAPI step (pass the raw key into the decrypt function in tests)

Extend `tools/Test-SubmissionsExtractorConsole.ps1` only for the export path. Run the existing script after the CLI change and confirm the sample what-if and temp extract still match. Do not point that script at a live URL. A live smoke run, when someone wants one, uses `--whatif` and `--submissions-dir` on a temp folder.

## Order of work

1. Capture the logged-in request and write the field table into a short comment at the top of `LiveSubmissionMapper.cs` once the names are real.
2. Mapper plus fixture tests.
3. Client page loop against a fake `HttpMessageHandler`, including retries and failed later pages.
4. `BrowserCookieProvider`, with `v10` and `v20` as separate paths, plus `--cookie-file`.
5. `LiveSubmissionSource` wiring those pieces. Throw on an incomplete fetch.
6. `Program.cs` flags, mutual exclusion, and exit codes.
7. README.
8. Run `tools/Test-SubmissionsExtractorConsole.ps1` and the new test project.

## Left out on purpose

The `initialData` HTML page stays research notes in `plan.md`. It is a large HTML document, the logged-out embed is empty, and a fallback would turn a bad API URL into an empty success. Add it only after a logged-in capture shows full source inside that embed and the JSON API cannot be called.

No Firefox cookie store. No change to naming, score rules, project scaffolding, or solution-file behavior.
