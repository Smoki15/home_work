using System;
using System.Text;

class Program
{
    static Random random = new Random();

    static void Main()
    {
        Console.Write("Enter the password length: ");
        int length = int.Parse(Console.ReadLine());

        Console.Write("Include numbers (0-9)? (y/n): ");
        bool useDigits = Console.ReadLine().ToLower() == "y";

        Console.Write("Include lowercase letters (a-z)? (y/n): ");
        bool useLower = Console.ReadLine().ToLower() == "y";

        Console.Write("Include capital letters (A-Z)? (y/n): ");
        bool useUpper = Console.ReadLine().ToLower() == "y";

        Console.Write("Include special characters (!@#$%^&*)? (y/n): ");
        bool useSpecial = Console.ReadLine().ToLower() == "y";


        if (!useDigits && !useLower && !useUpper && !useSpecial)
        {
            Console.WriteLine("ERROR: You must select at least one character set!");
            return;
        }

        string password = GeneratePassword(length, useDigits, useLower, useUpper, useSpecial);
        Console.WriteLine($"Generated password: {password}");
    }

    static string GeneratePassword(int length, bool digits, bool lower, bool upper, bool special)
    {
        StringBuilder availableChars = new StringBuilder();

        if (digits) availableChars.Append(GetDigits());
        if (lower) availableChars.Append(GetLowerLetters());
        if (upper) availableChars.Append(GetUpperLetters());
        if (special) availableChars.Append(GetSpecialSymbols());

        StringBuilder password = new StringBuilder();

        for(int i = 0; i < length; i++)
        {
            password.Append(GetRandomItem(availableChars.ToString()));
        }

        return password.ToString();
    }

    static char GetRandomItem(string source)
    {
        return source[random.Next(source.Length)];
    }

    static string GetDigits()
    {
        return "0123456789";
    }

    static string GetLowerLetters()
    {
        return "abcdefghijklmnopqrstuvwxyz";
    }

    static string GetUpperLetters()
    {
        return "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    }

    static string GetSpecialSymbols()
    {
        return "!@#$%^&*";
    }

}
