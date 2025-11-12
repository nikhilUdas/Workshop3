using System;
using System.Collections.Generic;

class Task6
{
    public static void Exception(string[] args)
    {
        try
        {
            Console.WriteLine("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("You entered: " + num);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
        finally
        {
            Console.WriteLine("Program execution completed.");
        }

        try
        {
            Console.WriteLine("Enter a password: ");
            string password = Console.ReadLine();

            if (password.Length < 6)
                throw new Exception("Password must be at least 6 characters long.");
            Console.WriteLine("Password satisfied the requirement.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }         
        }
    }
