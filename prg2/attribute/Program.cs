using System;

// Define a custom attribute
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class DeveloperInfoAttribute : Attribute
{
    public string AuthorName { get; }
    public string VersionNumber { get; }

    public DeveloperInfoAttribute(string authorName, string versionNumber)
    {
        AuthorName = authorName;
        VersionNumber = versionNumber;
    }
}

// Apply the attribute to a class and method
[DeveloperInfo("Jeniston", "1.0")]
public class DemoApplication
{
    [DeveloperInfo("Jeniston", "1.1")]
    public void ShowMessage()
    {
        Console.WriteLine("Attribute Based Program in C#");
    }
}

class Program
{
    static void Main()
    {
        // Get attribute details using reflection
        Type typeInfo = typeof(DemoApplication);
        foreach (object attribute in typeInfo.GetCustomAttributes(false))
        {
            DeveloperInfoAttribute devInfo = attribute as DeveloperInfoAttribute;
            if (devInfo != null)
                Console.WriteLine($"Class Author: {devInfo.AuthorName}, Version: {devInfo.VersionNumber}");
        }

        DemoApplication demo = new DemoApplication();
        demo.ShowMessage();
    }
}
