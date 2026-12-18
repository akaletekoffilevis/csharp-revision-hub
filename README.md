# C# Revision Hub

Révision rapide C# / ASP.NET / Blazor / Architecture, du débutant à l'expert.

## Structure

```
.
├── docs/            # recaps conceptuels + liens Microsoft Learn
├── src/
│   ├── 01-Beginner/        # console : bases C#
│   ├── 02-Intermediate/    # console : POO, génériques, LINQ, async
│   ├── 03-Advanced/        # console : delegates, reflection, spans, DI
│   ├── 04-WebApi/          # ASP.NET Core Web API (Minimal API + EF Core)
│   ├── 05-Blazor/          # Blazor Server
│   └── 06-Architecture/    # Clean Arch + DDD + samples N-tiers/MVVM/MVC
├── exercises/       # exercices supplémentaires (TODO)
└── CSharpRevision.sln
```

## Lancer

```powershell
# Console
dotnet run --project src/01-Beginner
dotnet run --project src/02-Intermediate
dotnet run --project src/03-Advanced

# Web API
dotnet run --project src/04-WebApi
# Swagger : https://localhost:5001/swagger

# Blazor
dotnet run --project src/05-Blazor

# Architecture demo
dotnet run --project src/06-Architecture/Presentation
```

## Niveaux

- **Débutant** : variables, types, opérateurs, conditions, boucles, tableaux, méthodes, classes.
- **Intermédiaire** : POO, héritage, interfaces, génériques, collections, LINQ, async/await, exceptions.
- **Expert** : delegates/events, reflection, Span<T>, records, pattern matching, DI, source generators, performance.

## Docs officielles
Voir `docs/links-microsoft-docs.md`.