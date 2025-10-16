using System;

class StudentNames
{
    private string[] names = new string[5];

    // Indexer declaration
    public string this[int index]
    {
        get { return names[index]; }
        set { names[index] = value; }
    }
}

class Program
{
    static void Main()
    {
        StudentNames s = new StudentNames();

        // Assign values using indexer
        s[0] = "Jeniston";
        s[1] = "John";
        s[2] = "Alice";
        s[3] = "David";
        s[4] = "Mary";

        // Access values using indexer
        Console.WriteLine("Student Names:");
        for (int i = 0; i < 5; i++)
            Console.WriteLine(s[i]);
    }
}
