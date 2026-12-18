using Beginner.Lessons;
using Beginner.Exercises;

Console.WriteLine("=== C# Beginner Revision ===");
Console.WriteLine("1) Lessons (demo)");
Console.WriteLine("2) Exercises (run checks)");
Console.Write("Choice: ");
var choice = Console.ReadLine();

if (choice == "1")
{
    Basics.Run();
    ControlFlow.Run();
    ArraysCollections.Run();
    MethodsClasses.Run();
    StringsEnums.Run();
    MethodsAdvanced.Run();
}
else if (choice == "2")
{
    ExerciseRunner.RunAll();
}
else
{
    Console.WriteLine("Bye!");
}