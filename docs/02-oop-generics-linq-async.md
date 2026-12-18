# Intermédiaire : POO, Génériques, LINQ, Async

## POO
- Encapsulation, héritage, polymorphisme, abstraction.
- `abstract`, `virtual`, `override`, `sealed`, `base`.
- Interfaces : contrat; préférer composition à l'héritage.

## Génériques
- `List<T>`, méthodes génériques `Max<T>(T a, T b) where T : IComparable<T>`.
- Contraintes : `where T : class, new()`, `struct`, `IComparable<T>`.

## LINQ
- Méthodes d'extension : `Where, Select, OrderBy, GroupBy, Aggregate, Sum, Max`.
- Syntaxe requête : `from x in xs where ... select ...`.
- Différé (lazy) jusqu'à énumération; matérialiser avec `ToList()`.

## Async/await
- `Task`, `Task<T>`, `async`/`await`, `Task.WhenAll/WhenAny`.
- `CancellationToken`, `IProgress<T>`.
- Ne pas bloquer avec `.Result`/`.Wait()` (deadlocks).

## Exceptions
- `try/catch/finally`, exceptions personnalisées, `throw` vs `throw ex`.

MS Learn : https://learn.microsoft.com/en-gb/dotnet/csharp/programming-guide/