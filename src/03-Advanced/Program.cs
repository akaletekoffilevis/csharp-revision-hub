using Advanced.Lessons;
using Advanced.Exercises;

Console.WriteLine("=== C# Advanced Revision ===");
Console.WriteLine("1) Lessons");
Console.WriteLine("2) Exercises");
Console.Write("Choice: ");
var c = Console.ReadLine();
if (c == "1")
{
    DelegatesEvents.Run();
    ReflectionDemo.Run();
    SpanMemory.Run();
    Records.Run();
    PatternMatching.Run();
    DependencyInjection.Run();
    await Concurrency.Run();
    UnsafePointers.Run();
}
else if (c == "2")
{
    await Advanced.Exercises.ExerciseRunner.RunAll();
}
else Console.WriteLine("Bye!");