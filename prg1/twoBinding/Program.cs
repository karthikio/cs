using System;
using System.Reflection;

class LateBindingDemo
{
    static void Main()
    {
        // Load the assembly (here using current assembly for demo)
        Assembly asm = Assembly.GetExecutingAssembly();

        // Create object dynamically using class name
        object obj = asm.CreateInstance("Sample");

        // Get method info
        MethodInfo mi = obj.GetType().GetMethod("Show");

        // Call the method at runtime (late binding)
        mi.Invoke(obj, null);
    }
}

public class Sample
{
    public void Show()
    {
        Console.WriteLine("Hello! This is Late Binding in C#.");
    }
}
