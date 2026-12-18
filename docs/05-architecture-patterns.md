# Patterns d'architecture

## N-tiers
- Présentation / Logique métier / Accès données. Simple mais couplage fort.

## MVC
- Model-View-Controller : séparation UI/logique; ASP.NET Core MVC.

## MVVM
- Model-View-ViewModel : binding, commandes; typique WPF/MAUI/Blazor.

## Clean Architecture
- Domain (entités, règles) au centre; Application (use cases); Infrastructure (impl détails); Presentation.
- Dépendances pointent vers le centre (inversion de dépendances).

## DDD
- Ubiquitous language, Bounded Context, Aggregates, Entities, Value Objects.
- Repositories, Domain Services, Domain Events.

## Microservices
- Services autonomes par capacité métier; communication sync (HTTP/gRPC) ou async (messaging).
- Patterns : API Gateway, CQRS, Saga, Outbox, Circuit Breaker.

Voir `src/06-Architecture` pour un exemple Clean+DDD runnable.