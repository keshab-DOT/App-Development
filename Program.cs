using System;
using System.ComponentModel;

class Program
{
    public static void Main(string[] args)
    {
        //Task 1
        operators opt1 = new operators();
        Console.WriteLine("Task 1");
        Console.WriteLine("\nAddition: " + opt1.Addition(3, 4));
        Console.WriteLine("Subtraction: " + opt1.Subtract(10, 4));
        Console.WriteLine("Multiplication: " + opt1.Multiply(2.5, 3));
        Console.WriteLine("Division: " + opt1.Divide(10, 2));


        opt1.OddEvenFinder(7);
        Console.WriteLine("\nTask 2");

        NullOperators obj2 = new NullOperators();
        obj2.PerformNullChecks();
    }
}