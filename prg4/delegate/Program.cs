using System;

delegate void MyDelegate();

class Delegatedemo()
{
    public static void MethodOne()
    {
        Console.WriteLine("Method one");
    }
    public static void MethodTwo()
    {
        Console.WriteLine("Method two");
    }

    static void Main()
    {
        MyDelegate d1 = MethodOne;
        MyDelegate d2 = MethodTwo;
        MyDelegate mult = d1 + d2;
        mult();
    }
}
