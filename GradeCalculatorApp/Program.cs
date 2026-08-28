using System;

namespace GradeCalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Grade Calculator ===");
            Console.Write("Enter a numerical grade (0-100): ");

            string input = Console.ReadLine();

            if (!double.TryParse(input, out double grade))
            {
                Console.WriteLine("Invalid input. Please enter a numeric value.");
                return;
            }

            if (grade < 0 || grade > 100)
            {
                Console.WriteLine("Invalid grade. Please enter a value between 0 and 100.");
                return;
            }

            char letterGrade;

            if (grade >= 90)
                letterGrade = 'A';
            else if (grade >= 80)
                letterGrade = 'B';
            else if (grade >= 70)
                letterGrade = 'C';
            else if (grade >= 60)
                letterGrade = 'D';
            else
                letterGrade = 'F';

            Console.WriteLine($"Grade {grade} corresponds to letter grade: {letterGrade}");
        }
    }
}
