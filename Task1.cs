// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

class Operators
{
    public static void Abc(string[] args)
    {
        Console.WriteLine("Enter a number: ");
        int a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter another number: ");
        int b = Convert.ToInt32(Console.ReadLine());

        int sum = a + b;
        Console.WriteLine("Sum: " + sum);

        int difference = a - b;
        Console.WriteLine("Difference: " + difference);

        int product = a * b;
        Console.WriteLine("Product: " + product);

        double division = a / b;
        Console.WriteLine("Division: " + division);
        OddEvenFinder(args);
    }
    static void OddEvenFinder(string[] args)
    {
        Console.WriteLine("Enter a number to find if it is odd or even:");
        int num = Convert.ToInt32(Console.ReadLine());
        string Status = num % 2 == 0 ? "even" : "odd";
        Console.WriteLine(num + " is " + Status);
    }
}
