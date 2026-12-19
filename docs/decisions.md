# Decisions

Short notes on why things are the way they are.

| Decision | Why |
|---|---|
| .NET 10 (LTS), not 11 | A reviewer is more likely to have 10 installed. `global.json` pins the SDK. |
| Razor Pages, not MVC or React | One page, one form. Page-per-file keeps it simple, and it matches the .NET stack in the spec. React would add a build step for little gain. |
| Server-rendered table with CSS bars | No chart or grid library needed for a short list. Fewer dependencies, and tests can check plain HTML. |
| Form uses GET | Results have a URL that can be bookmarked or shared, and tests can request it directly. |
| Typed `HttpClient` behind interfaces | `IHttpClientFactory` handles connection reuse. Interfaces let tests swap in fakes. |
| Hand-written fakes, not a mocking library | The interfaces are tiny. Fakes are easier to read and need no extra package. |
| A stub `HttpMessageHandler` for client tests | Tests the real client code (URL, JSON, status handling) without touching the network. |
| Validation separate from the page | A pure class with the latest month passed in, so tests are simple and deterministic. |
| Form values bound as strings | I control parsing with `InvariantCulture`, so "51.44" works on a machine with a comma-decimal culture, and "abc" gets a proper message. |
| Postcode lookup via postcodes.io | Free, no key. People know their postcode, not their latitude and longitude. |
| Month list built from `crime-last-updated` | Data lags by a couple of months, so hard-coded months would break. |
| Unknown categories get a tidied label | The API may add categories. The page should not break or show a blank. |
| Friendly errors from the clients | 503 (too many crimes), 429, timeouts and network failures are expected, not exceptional. |
| No database | Nothing to store. Caching is listed as a next step. |