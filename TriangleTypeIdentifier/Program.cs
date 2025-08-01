using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Triangle Type Identifier ===");

        double side1 = ReadSide("first");
        double side2 = ReadSide("second");
        double side3 = ReadSide("third");

        if (IsValidTriangle(side1, side2, side3))
        {
            if (side1 == side2 && side2 == side3)
                Console.WriteLine("This is an Equilateral triangle.");
            else if (side1 == side2 || side2 == side3 || side1 == side3)
                Console.WriteLine("This is an Isosceles triangle.");
            else
                Console.WriteLine("This is a Scalene triangle.");
        }
        else
        {
            Console.WriteLine("The entered sides do not form a valid triangle.");
        }
    }

    static double ReadSide(string name)
    {
        double side;
        Console.Write($"Enter the length of the {name} side: ");
        while (!double.TryParse(Console.ReadLine(), out side) || side <= 0)
        {
            Console.Write($"Invalid input. Please enter a positive number for the {name} side: ");
        }
        return side;
    }

    static bool IsValidTriangle(double a, double b, double c)
    {
        return a + b > c && b + c > a && a + c > b;
    }
}
