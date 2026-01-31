using System;
using Microsoft.AspNetCore.Identity;

class Program
{
    static void Main()
    {
        string password = "Aa30112006"; // your plain password

        var passwordHasher = new PasswordHasher<object>();
        string hashedPassword = passwordHasher.HashPassword(null, password);

        Console.WriteLine("Hashed password:");
        Console.WriteLine(hashedPassword);
    }
}