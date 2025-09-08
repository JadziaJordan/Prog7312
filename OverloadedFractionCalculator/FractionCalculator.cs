using System;

namespace OverloadedFractionCalculator
{
    public class FractionCalculator
    {
        // Add two fractions
        public Fraction Add(Fraction a, Fraction b)
        {
            return a + b;
        }

        // Subtract two fractions
        public Fraction Subtract(Fraction a, Fraction b)
        {
            return a - b;
        }

        // Multiply two fractions
        public Fraction Multiply(Fraction a, Fraction b)
        {
            return a * b;
        }

        // Divide two fractions
        public Fraction Divide(Fraction a, Fraction b)
        {
            return a / b;
        }

        // Increment a fraction
        public Fraction Increment(Fraction a)
        {
            return ++a;
        }

        // Decrement a fraction
        public Fraction Decrement(Fraction a)
        {
            return --a;
        }

        // Compare fractions (returns string result for readability)
        public string Compare(Fraction a, Fraction b)
        {
            if (a == b)
                return $"{a} is equal to {b}";
            else if (a > b)
                return $"{a} is greater than {b}";
            else
                return $"{a} is less than {b}";
        }
    }
}
