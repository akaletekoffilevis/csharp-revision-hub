# Architecture — Modèles de dossiers et fichiers

Arborescences de référence pour chaque pattern. À adapter selon le projet.

## N-tiers (3 couches)

```
MyApp/
├── MyApp.UI/                  # Présentation (WinForms/WPF/Console/Web)
│   ├── Views/
│   ├── ViewModels/            # si MVVM
│   └── Program.cs
├── MyApp.BLL/                 # Logique métier
│   ├── Services/
│   ├── DTOs/
│   └── Interfaces/
├── MyApp.DAL/                 # Accès données
│   ├── Repositories/
│   ├── Entities/
│   └── DbContext.cs
└── MyApp.Common/              # Utilitaires partagés
```

Dépendances : UI -> BLL -> DAL (chaque couche ne connaît que la précédente).

## MVC (ASP.NET Core)

```
MyWebApp/
├── Controllers/
│   └── ProductsController.cs
├── Models/
│   ├── Product.cs
│   └── ViewModels/
├── Views/
│   ├── Products/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   └── Shared/
│       └── _Layout.cshtml
├── Services/
├── Data/
│   └── AppDbContext.cs
├── wwwroot/
└── Program.cs
```

## MVVM

```
MyApp/
├── Models/                    # entités/domaine
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── RelayCommand.cs
│   └── ViewModelBase.cs       # INotifyPropertyChanged
├── Views/
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs     # code-behind minimal
├── Services/
└── App.xaml
```

Binding : View <-> ViewModel via DataContext; ViewModel ne connaît pas la View.

## Clean Architecture

```
src/
├── Domain/                    # cœur : aucune dépendance externe
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Interfaces/            # ports (IRepository, IUnitOfWork)
│   └── DomainEvents/
├── Application/               # use cases
│   ├── UseCases/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Validators/
├── Infrastructure/            # adapters
│   ├── Persistence/
│   │   ├── Repositories/
│   │   └── DbContext.cs
│   ├── ExternalServices/
│   └── DependencyInjection.cs
└── Presentation/ (ou WebApi/)  # point d'entrée
    ├── Controllers/
    └── Program.cs
```

Règle : les dépendances pointent vers le centre (Domain). Infrastructure implémente les interfaces de Domain/Application.

## DDD (Bounded Context)

```
src/
├── Ordering/                  # contexte métier
│   ├── Domain/
│   │   ├── Aggregates/
│   │   │   └── Order/
│   │   │       ├── Order.cs       # aggregate root
│   │   │       ├── OrderItem.cs   # entity
│   │   │       └── OrderId.cs     # value object
│   │   ├── Events/            # Domain Events
│   │   ├── Services/          # Domain Services
│   │   └── Interfaces/        # repositories (ports)
│   ├── Application/
│   │   ├── Commands/
│   │   ├── Queries/
│   │   └── Handlers/
│   └── Infrastructure/
├── Catalog/
│   └── ... (même structure)
└── SharedKernel/              # concepts partagés
```

## Microservices

```
repo-root/
├── services/
│   ├── orders-service/
│   │   ├── src/Ordering.Api/
│   │   ├── src/Ordering.Domain/
│   │   ├── Dockerfile
│   │   └── orders-service.csproj
│   ├── catalog-service/
│   │   └── ...
│   └── identity-service/
├── shared/
│   └── contracts/             # DTOs/events partagés (NuGet interne)
├── gateway/                   # API Gateway (YARP / Ocelot)
├── infra/
│   ├── docker-compose.yml
│   └── k8s/
└── README.md
```

Communication : sync (HTTP/gRPC) via gateway, async (RabbitMQ/Kafka) via events. Chaque service a sa propre DB.

## Hexagonal (Ports & Adapters)

```
src/
├── Core/                      # domaine + application
│   ├── Domain/
│   └── Application/
│       └── Ports/             # interfaces (driving/driven)
├── Adapters/
│   ├── In/                    # REST controllers, CLI, gRPC
│   └── Out/                   # DB repos, email, external APIs
└── CompositionRoot/           # DI wiring
```
