namespace Presentation;

public static class FolderStructures
{
    public static void Run()
    {
        Console.WriteLine("\n=== Architecture folder structures ===");
        Console.WriteLine("Choose: 1) N-tiers 2) MVC 3) MVVM 4) Clean 5) DDD 6) Microservices 7) Hexagonal");
        Console.Write("Choice: ");
        var c = Console.ReadLine();
        string tree = c switch
        {
            "1" => Ntier,
            "2" => Mvc,
            "3" => Mvvm,
            "4" => Clean,
            "5" => Ddd,
            "6" => Micro,
            "7" => Hex,
            _ => Clean
        };
        Console.WriteLine(tree);
    }

    const string Ntier = """
N-tiers:
MyApp/
├── MyApp.UI/
├── MyApp.BLL/
│   ├── Services/
│   └── DTOs/
├── MyApp.DAL/
│   ├── Repositories/
│   └── Entities/
└── MyApp.Common/
""";

    const string Mvc = """
MVC (ASP.NET Core):
MyWebApp/
├── Controllers/
├── Models/
├── Views/
│   └── Shared/_Layout.cshtml
├── Services/
├── Data/AppDbContext.cs
├── wwwroot/
└── Program.cs
""";

    const string Mvvm = """
MVVM:
MyApp/
├── Models/
├── ViewModels/
│   ├── ViewModelBase.cs
│   └── MainViewModel.cs
├── Views/
├── Services/
└── App.xaml
""";

    const string Clean = """
Clean Architecture:
src/
├── Domain/ (Entities, ValueObjects, Interfaces)
├── Application/ (UseCases, DTOs)
├── Infrastructure/ (Persistence, ExternalServices)
└── Presentation/ (Controllers, Program.cs)
""";

    const string Ddd = """
DDD (Bounded Context):
src/
├── Ordering/
│   ├── Domain/ (Aggregates, Events, Services)
│   ├── Application/ (Commands, Queries)
│   └── Infrastructure/
├── Catalog/
└── SharedKernel/
""";

    const string Micro = """
Microservices:
repo-root/
├── services/
│   ├── orders-service/
│   ├── catalog-service/
│   └── identity-service/
├── shared/contracts/
├── gateway/
├── infra/ (docker-compose, k8s)
└── README.md
""";

    const string Hex = """
Hexagonal:
src/
├── Core/
│   ├── Domain/
│   └── Application/Ports/
├── Adapters/
│   ├── In/ (REST, CLI)
│   └── Out/ (DB, Email)
└── CompositionRoot/
""";
}