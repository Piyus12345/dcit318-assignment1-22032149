using System;

namespace TicketPriceCalculatorApp
{
    class Program
    {
        const decimal RegularPrice = 10m;
        const decimal DiscountedPrice = 7m;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Movie Ticket Price Calculator ===");
            Console.Write("Enter your age: ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out int age))
            {
                Console.WriteLine("Invalid input. Please enter a whole number.");
                return;
            }

            if (age < 0)
            {
                Console.WriteLine("Invalid age. Age cannot be negative.");
                return;
            }

            decimal price;

            if (age >= 65 || age <= 12)
                price = DiscountedPrice;
            else
                price = RegularPrice;

            Console.WriteLine($"Ticket price for age {age}: GHC{price}");
        }
    }
}
