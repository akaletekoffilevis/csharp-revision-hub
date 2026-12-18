# ASP.NET Core & Blazor

## Web API
- Minimal APIs : `app.MapGet/Post/...`.
- Controllers + attributs `[ApiController]`, `[Route]`.
- EF Core : DbContext, migrations, `UseInMemoryDatabase` pour tests.
- Middleware pipeline, DI, configuration, logging.

## Blazor
- Composants `.razor`, binding `@bind`, événements `@onclick`.
- Modes : Server, WebAssembly, Auto (Hybrid).
- Services injectés via `@inject`, routage `@page`.

## Auth & validation
- DataAnnotations, FluentValidation.
- JWT, Identity, policies.

MS Learn : https://learn.microsoft.com/en-gb/aspnet/core/