using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Presentation;

public class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class CounterViewModel : ObservableObject
{
    private int _count;
    public int Count { get => _count; set { _count = value; OnPropertyChanged(); } }
    public void Increment() => Count++;
}

public static class MvvmDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== MVVM demo ===");
        var vm = new CounterViewModel();
        vm.PropertyChanged += (s, e) => Console.WriteLine($"PropertyChanged: {e.PropertyName} = {vm.Count}");
        Console.WriteLine("Incrementing 3 times:");
        vm.Increment(); vm.Increment(); vm.Increment();
    }
}