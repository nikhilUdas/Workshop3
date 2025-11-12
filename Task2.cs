using System;
using System.Collections.Generic;

class NullOperations
{
    public static void PerformNullChecks(string[] args)
    {
        string username = null;
        string status = username == null ? "Username is not available" : "Username is: " + username;
        Console.WriteLine(status);
        NullCoalescingoperator(args);
    }
    
    static void NullCoalescingoperator(string[] args)
    {
        string username = null;
        string status = username ?? "Username is not availiable";
        Console.WriteLine(status);
    }
}