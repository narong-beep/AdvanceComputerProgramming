using System;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            WS09();
        }

        private static void Setup()
        {
            Console.WriteLine("Ready for Chapter 3");
        }

        // WS01: if / else
        private static void WS01()
        {
            Console.Write("Score (0-100): ");
            int score = int.Parse(Console.ReadLine()!);

            if (score >= 50)
            {
                Console.WriteLine("Pass");
            }
            else
            {
                Console.WriteLine("Fail");
            }
        }

        // WS02: multi-level grading
        private static void WS02()
        {
            Console.Write("Score (0-100): ");
            int score = int.Parse(Console.ReadLine()!);
            string grade;

            if (score >= 80)
            {
                grade = "A";
            }
            else if (score >= 70)
            {
                grade = "B";
            }
            else if (score >= 60)
            {
                grade = "C";
            }
            else if (score >= 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }
            Console.WriteLine($"Grade: {grade}");
        }

        // WS03: discount eligibility
        private static void WS03()
        {
            Console.Write("Purchase amount: ");
            decimal amount = decimal.Parse(Console.ReadLine()!);
            Console.Write("Member (Y/N): ");
            string? member = Console.ReadLine();
            bool isMember = member == "Y";
            decimal discount = 0;

            if (amount >= 0)
            {
                if ((isMember && amount >= 1000) || amount >= 2000)
                {
                    discount = amount * 0.10m;
                }
                Console.WriteLine($"Discount: {discount:F2}");
                Console.WriteLine($"Net: {amount - discount:F2}");
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }

        // WS04: switch calculator
        private static void WS04()
        {
            Console.WriteLine("1. Add  2. Subtract");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();
            if (choice == "1" || choice == "2")
            {
                Console.Write("First number: ");
                int a = int.Parse(Console.ReadLine()!);
                Console.Write("Second number: ");
                int b = int.Parse(Console.ReadLine()!);
                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Result: {a + b}");
                        break;
                    case "2":
                        Console.WriteLine($"Result: {a - b}");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }
        }

        // WS05: for loop sum
        private static void WS05()
        {
            Console.Write("Enter n (1-1000): ");
            int n = int.Parse(Console.ReadLine()!);
            if (n < 1 || n > 1000)
            {
                Console.WriteLine("Invalid n");
                return;
            }
            int total = 0;
            for (int i = 1; i <= n; i++)
            {
                total = total + i;
            }
            Console.WriteLine($"Total: {total}");
        }

        // WS06: while input validation
        private static void WS06()
        {
            int score;
            Console.Write("Score (0-100): ");
            string? input = Console.ReadLine();
            while (!int.TryParse(input, out score) ||
                   score < 0 || score > 100)
            {
                if (input == null)
                {
                    return;
                }
                Console.Write("Invalid; try again: ");
                input = Console.ReadLine();
            }
            Console.WriteLine($"Accepted: {score}");
        }

        // WS07: do...while menu
        private static void WS07()
        {
            string? choice;
            do
            {
                Console.WriteLine("1. Hello  0. Exit");
                Console.Write("Choice: ");
                choice = Console.ReadLine();
                if (choice == null)
                {
                    return;
                }
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Hello C#");
                        break;
                    case "0":
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            } while (choice != "0");
        }

        // WS08: break / continue
        private static void WS08()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Check {i}");
                if (i == 3)
                {
                    Console.WriteLine("Found 3");
                    break;
                }
            }
            Console.Write("Odd: ");
            for (int i = 1; i <= 5; i++)
            {
                if (i % 2 == 0)
                {
                    continue;
                }
                Console.Write($"{i} ");
            }
            Console.WriteLine();
        }

        // WS09: nested loop multiplication table
        private static void WS09()
        {
            int size = 3;
            for (int row = 1; row <= size; row++)
            {
                for (int column = 1; column <= size; column++)
                {
                    Console.Write($"{row * column,4}");
                }
                Console.WriteLine();
            }
        }
    }
}