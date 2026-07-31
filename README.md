# dotnet-ci-webapi-3

A minimal **ASP.NET Core (C#) Web API** — a runnable service used to demo the full
CI pipeline including the **publish -> container image** phase.

- `src/CurrencyApi` — minimal-API service with `/`, `/health`, `/currencies`, `/convert`.
- `src/CurrencyApi/CurrencyConverter.cs` — currency conversion logic (unit-tested, Sonar-analyzed).
- `tests/CurrencyApi.Tests` — xUnit tests.
- `Dockerfile` — real multi-stage build; the CI publish phase uses it, so the pushed image runs.

There is intentionally **no CI workflow** — it's meant to have one generated via a pull request.
