using System;
using System.Collections.Generic;

class Task5
{
    public static void loop(String[] args)
    {
        Console.WriteLine("Enter a number:");
        int N = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        for (int i = 1; i <= N; i++)
        {
            sum += i;
        }
        Console.WriteLine($"Sum from 1 to {N} = {sum}");
    
        int num = 1;
        while (num <= 20)
        {
            if (num == 15) break;
            if (num % 4 == 0)
            {
                num++;
                continue;
            }
            Console.Write(num + " ");
            num++;
        }
        Console.WriteLine();

        int[] arr = { 2, 4, 6, 8, 10 };
        int arraySum = 0;
        foreach (int i in arr)
            arraySum += i;
        Console.WriteLine($"Sum of array elements = {arraySum}");
    }
}