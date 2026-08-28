using System;

namespace TriangleTypeIdentifierApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Triangle Type Identifier ===");

            double sideA = ReadSide("Enter the length of side A: ");
            double sideB = ReadSide("Enter the length of side B: ");
            double sideC = ReadSide("Enter the length of side C: ");

            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
            {
                Console.WriteLine("Invalid input. Side lengths must be positive numbers.");
                return;
            }

            // Check that the sides can actually form a triangle
            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            {
                Console.WriteLine("These side lengths cannot form a valid triangle.");
                return;
            }

            string triangleType;

            if (sideA == sideB && sideB == sideC)
                triangleType = "Equilateral";
            else if (sideA == sideB || sideB == sideC || sideA == sideC)
                triangleType = "Isosceles";
            else
                triangleType = "Scalene";

            Console.WriteLine($"The triangle with sides {sideA}, {sideB}, {sideC} is: {triangleType}");
        }

        static double ReadSide(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double value))
            {
                Console.WriteLine("Invalid input detected. Defaulting to 0.");
                return 0;
            }

            return value;
        }
    }
}
