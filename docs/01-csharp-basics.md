# C# Basics (Débutant)

## Types & variables
- Value types: `int, double, bool, char, struct, enum`.
- Reference types: `class, string, array, interface, delegate`.
- Nullable: `int?`, `string?` (NRT avec `<Nullable>enable</Nullable>`).
- `var` infère le type à la compilation.

## Opérateurs
- Arithmétiques `+ - * / %`, comparaison `== != < >`, logiques `&& || !`.
- Null-coalescing `??`, null-conditional `?.`, ternaire `?:`.

## Contrôle de flux
- `if/else`, `switch` (statement & expression), `for, while, do-while, foreach`.
- Pattern matching dans switch : `case int i when i > 0`.

## Collections
- Tableaux `int[]`, `List<T>`, `Dictionary<K,V>`, `HashSet<T>`, `Queue<T>`, `Stack<T>`.

## Méthodes
- Surcharge, paramètres optionnels, `params`, expressions lambda `=>`.
- Classes : propriétés `{ get; set; }`, constructeurs, `this`.

## Exercices
Voir `src/01-Beginner`. MS Learn : https://learn.microsoft.com/en-gb/dotnet/csharp/fundamentals/