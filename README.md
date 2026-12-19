# Crime Summary

A small ASP.NET Core (.NET 10) web app. Enter a UK postcode (or a latitude and longitude) and a month, and it shows the crimes recorded within one mile, grouped by category with counts and percentages.

Data comes from the [data.police.uk](https://data.police.uk/docs/) street-level crimes API. Postcodes are turned into coordinates with [postcodes.io](https://postcodes.io/).

## Run it

Requires the .NET 10 SDK (see `global.json`). The solution uses the new `.slnx` format, which the .NET 10 SDK and Visual Studio 2026 open natively.

```
dotnet run --project CrimeSummary.Web
```

Then open the https address it prints. Both APIs need no key, but you do need an internet connection to use the app.

## Test it

```
dotnet test
```

The tests use fakes for both external services, so they need no internet connection and run in a couple of seconds.

## How it is built

- **ASP.NET Core Razor Pages.** One page with a thin `IndexModel`, server-rendered HTML. The form uses GET, so every result has a shareable URL.
- **`CrimeSearchValidator`:** pure validation (ranges, a rough UK bounding box, month format and range, postcode shape). No network and no clock; the latest available month is passed in.
- **`CrimeSummaryService`:** groups the crimes by category, counts them, works out each share and sorts them. The grouping is a pure static method, so it is easy to test.
- **`PoliceCrimeClient` and `PostcodeClient`:** typed `HttpClient`s behind interfaces (`IPoliceCrimeClient`, `IPostcodeClient`). Timeouts, network failures, 429 and 503 responses become friendly messages.
- **UI:** plain CSS and a small amount of vanilla JavaScript (switching between postcode and coordinates, a "Searching…" button state). The page still works with JavaScript off, because the server validates everything.

See [`docs/decisions.md`](docs/decisions.md) for why.

## Tests

| Kind | What it covers |
|---|---|
| Unit | Validator rules and boundaries, summary grouping, sorting and percentages, category labels, and both API clients (using a stub HTTP handler, so no real calls) |
| Integration | The real app running in memory with fake API clients: form, search by postcode and coordinates, validation errors, empty results and service failures |

Tests were written first wherever the code is pure logic (validator, summary, clients).

## Assumptions

- "Last year" means the latest month the API has data for, plus the 11 before it (12 months).
- The one-mile radius is applied by the police API itself.
- The UK check (latitude 49.8 to 60.9, longitude -8.7 to 1.8) is an approximate rectangle. It is only there to catch obvious mistakes such as New York, and it includes some sea and a little of France.
- The API covers England, Wales and Northern Ireland. For Scotland it only has British Transport Police data, so crime levels look much lower there. The page says so.
- If an area has more than 10,000 crimes the police API returns a 503. The page explains this instead of crashing.

## With more time

- Browser tests. End-to-end tests of the form (Selenium WebDriver in C#, or Playwright for .NET) to cover the JavaScript and the real rendered page.
- Continuous integration. A GitHub Actions workflow that builds and runs `dotnet test` on every push.
- Resilience. Retries with backoff and a circuit breaker for the HTTP calls (`Microsoft.Extensions.Http.Resilience`).
- Caching. Cache API responses (in memory first, then a database) to be kind to the public APIs and make repeat searches instant.
- Contract tests. A small, separate set of tests that call the real APIs on a schedule, so a change in their response shape is noticed early.
- Better location input. Pick the location on a map, and use a proper UK boundary check in place of the bounding box.
- Smarter Scotland warning. Show the Scotland note only for locations in Scotland, once there is a boundary check.
- More data. More than one month or a date range, a comparison with the previous month, and CSV export.
- Accessibility audit. Automated checks (axe) and a screen-reader pass. The page already uses labels, a table caption and visible focus styles.
- Operations. Structured logging, a health-check endpoint and a Dockerfile for deployment.