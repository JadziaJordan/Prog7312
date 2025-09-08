using System;

namespace OverloadedFractionCalculator
{
    public class Fraction
    {
        private int numerator;
        private int denominator;

        public Fraction(int num, int den)
        {
            if (den == 0)
                throw new ArgumentException("Denominator cannot be zero.");

            numerator = num;
            denominator = den;
            Simplify();
        }

        // Simplify the fraction (reduce to lowest terms)
        private void Simplify()
        {
            int gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            numerator /= gcd;
            denominator /= gcd;

            // Keep denominator positive
            if (denominator < 0)
            {
                numerator *= -1;
                denominator *= -1;
            }
        }

        // Euclidean Algorithm for GCD
        private int GCD(int a, int b)
        {
            return b == 0 ? a : GCD(b, a % b);
        }

        // String representation
        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }

        // --- Operator Overloading ---

        // Addition
        public static Fraction operator +(Fraction a, Fraction b)
        {
            int num = a.numerator * b.denominator + b.numerator * a.denominator;
            int den = a.denominator * b.denominator;
            return new Fraction(num, den);
        }

        // Subtraction
        public static Fraction operator -(Fraction a, Fraction b)
        {
            int num = a.numerator * b.denominator - b.numerator * a.denominator;
            int den = a.denominator * b.denominator;
            return new Fraction(num, den);
        }

        // Multiplication
        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.numerator * b.numerator, a.denominator * b.denominator);
        }

        // Division
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Cannot divide by zero fraction.");
            return new Fraction(a.numerator * b.denominator, a.denominator * b.numerator);
        }

        // Increment (adds 1)
        public static Fraction operator ++(Fraction a)
        {
            return new Fraction(a.numerator + a.denominator, a.denominator);
        }

        // Decrement (subtracts 1)
        public static Fraction operator --(Fraction a)
        {
            return new Fraction(a.numerator - a.denominator, a.denominator);
        }

        // Equality
        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        // Less than
        public static bool operator <(Fraction a, Fraction b)
        {
            return (a.numerator * b.denominator) < (b.numerator * a.denominator);
        }

        // Greater than
        public static bool operator >(Fraction a, Fraction b)
        {
            return (a.numerator * b.denominator) > (b.numerator * a.denominator);
        }

        // Override Equals and GetHashCode for consistency
        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(numerator, denominator);
        }
    }
}
