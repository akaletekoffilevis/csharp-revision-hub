# Avancé

## Delegates & Events
- `delegate`, `Func<>`, `Action<>`, `Predicate<>`.
- Events : `event EventHandler<T>`; invocation null-safe `?.Invoke`.

## Reflection
- `typeof`, `GetType()`, `GetProperties()`, `Activator.CreateInstance`, `SetValue/GetValue`.

## Span<T> / Memory<T>
- Vues sur mémoire contiguë sans allocation; `stackalloc`.
- `ReadOnlySpan<char>` pour parsing sans string.

## Records
- Types immuables par défaut; égalité structurelle; `with` pour copie.
- Positional records, héritage de records.

## Pattern matching
- `is`, `switch` expressions, property/list patterns (C# 11).

## Dependency Injection
- `ServiceCollection`, lifetimes : Transient/Scoped/Singleton.
- `GetRequiredService<T>`, scopes.

MS Learn : https://learn.microsoft.com/en-gb/dotnet/csharp/whats-new/