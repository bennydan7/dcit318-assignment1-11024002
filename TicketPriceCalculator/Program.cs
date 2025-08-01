using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Ticket Price Calculator ===");
        Console.Write("Enter your age: ");

        string input = Console.ReadLine();
        if (int.TryParse(input, out int age) && age >= 0)
        {
            double price = (age <= 12 || age >= 65) ? 7.0 : 10.0;
            Console.WriteLine($"Your ticket price is: GHC{price:0.00}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid non-negative age.");
        }
    }
}
