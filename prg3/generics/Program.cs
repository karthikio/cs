using System;
using System.Collections.Generic;

class GenericsDemo
{
    static void Main()
    {
        // Create a generic List of integers
        List<int> numbers = new List<int>();

        // Add elements
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        // Display elements
        Console.WriteLine("List Elements:");
        foreach (int n in numbers)
            Console.WriteLine(n);

        // Create a generic Dictionary
        Dictionary<int, string> students = new Dictionary<int, string>();
        students.Add(1, "Jeniston");
        students.Add(2, "John");
        students.Add(3, "Alice");

        // Display key-value pairs
        Console.WriteLine("\nDictionary Elements:");
        foreach (KeyValuePair<int, string> s in students)
            Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
    }
}
