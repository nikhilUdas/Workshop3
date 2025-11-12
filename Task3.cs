using System;
using System.Collections.Generic;

class Switch
{
    public static void Age(string[] args)
    {
        Console.WriteLine("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());
        if (age < 13)
        {
            Console.WriteLine("You are a child.");
        }
        if (age >= 13 && age <= 19)
        {
            Console.WriteLine("you are a teenager.");
        }
        if (age >= 20)
        {
            Console.WriteLine("You are an adult.");
        }
    }
}