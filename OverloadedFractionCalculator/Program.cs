using System;

namespace OverloadedFractionCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            FractionCalculator calc = new FractionCalculator();

            Console.WriteLine("=== Overloaded Fraction Calculator ===\n");

            // Read first fraction
            Console.Write("Enter first fraction (a/b): ");
            Fraction f1 = ReadFraction();

            // Read second fraction
            Console.Write("Enter second fraction (a/b): ");
            Fraction f2 = ReadFraction();

            // Menu
            Console.WriteLine("\nChoose operation:");
            Console.WriteLine("1. Add (+)");
            Console.WriteLine("2. Subtract (-)");
            Console.WriteLine("3. Multiply (*)");
            Console.WriteLine("4. Divide (/)");
            Console.WriteLine("5. Increment first fraction (++f1)");
            Console.WriteLine("6. Decrement second fraction (--f2)");
            Console.WriteLine("7. Compare (==, !=, <, >)");
            Console.Write("\nEnter choice: ");

            int choice = int.Parse(Console.ReadLine());

            Console.WriteLine();
            switch (choice)
            {
                case 1:
                    Console.WriteLine($"Result: {f1} + {f2} = {calc.Add(f1, f2)}");
                    break;
                case 2:
                    Console.WriteLine($"Result: {f1} - {f2} = {calc.Subtract(f1, f2)}");
                    break;
                case 3:
                    Console.WriteLine($"Result: {f1} * {f2} = {calc.Multiply(f1, f2)}");
                    break;
                case 4:
                    Console.WriteLine($"Result: {f1} / {f2} = {calc.Divide(f1, f2)}");
                    break;
                case 5:
                    Console.WriteLine($"Result: ++{f1} = {calc.Increment(f1)}");
                    break;
                case 6:
                    Console.WriteLine($"Result: --{f2} = {calc.Decrement(f2)}");
                    break;
                case 7:
                    Console.WriteLine(calc.Compare(f1, f2));
                    Console.WriteLine($"{f1} == {f2} ? {f1 == f2}");
                    Console.WriteLine($"{f1} != {f2} ? {f1 != f2}");
                    Console.WriteLine($"{f1} < {f2} ? {f1 < f2}");
                    Console.WriteLine($"{f1} > {f2} ? {f1 > f2}");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\nThanks for using the Fraction Calculator!");
        }

        // Helper to read fraction input like "3/4"
        static Fraction ReadFraction()
        {
            string input = Console.ReadLine();
            string[] parts = input.Split('/');
            int num = int.Parse(parts[0]);
            int den = int.Parse(parts[1]);
            return new Fraction(num, den);
        }
    }
}
