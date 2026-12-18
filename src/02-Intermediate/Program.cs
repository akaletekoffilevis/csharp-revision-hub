using Intermediate.Lessons;
using Intermediate.Exercises;

Console.WriteLine("=== C# Intermediate Revision ===");
Console.WriteLine("1) Lessons");
Console.WriteLine("2) Exercises");
Console.Write("Choice: ");
var c = Console.ReadLine();
if (c == "1")
{
    Oop.Run();
    Interfaces.Run();
    Generics.Run();
    Linq.Run();
    await AsyncAwait.Run();
    Exceptions.Run();
    ExtensionMethods.Run();
    FileJson.Run();
    CollectionsYield.Run();
}
else if (c == "2")
{
    await Intermediate.Exercises.ExerciseRunner.RunAll();
}
else Console.WriteLine("Bye!");