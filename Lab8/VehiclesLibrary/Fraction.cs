using System;

namespace VehiclesLibrary
{
    /// <summary>
    /// Звичайний дріб num/den. Знаменник завжди додатний.
    /// </summary>
    public class Fraction
    {
        private readonly long num;   // чисельник
        private readonly long den;   // знаменник

        public long Numerator => num;
        public long Denominator => den;

        public Fraction() : this(0, 1)
        {
        }

        public Fraction(long whole) : this(whole, 1)
        {
        }

        public Fraction(long numerator, long denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменник дробу не може дорівнювати 0");
            // переносимо знак у чисельник
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            num = numerator;
            den = denominator;
        }

        public Fraction(Fraction other) : this(other.num, other.den)
        {
        }

        private static long Nsd(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b > 0)
            {
                (a, b) = (b, a % b);
            }
            return a == 0 ? 1 : a;
        }

        // повертає новий скорочений дріб
        public Fraction Reduce()
        {
            long d = Nsd(num, den);
            return new Fraction(num / d, den / d);
        }

        // ----- унарні операції -----
        public static Fraction operator +(Fraction f) => new Fraction(f);
        public static Fraction operator -(Fraction f) => new Fraction(-f.num, f.den);

        // ----- бінарні арифметичні операції (результат скорочується) -----
        public static Fraction operator +(Fraction a, Fraction b) =>
            new Fraction(a.num * b.den + b.num * a.den, a.den * b.den).Reduce();

        public static Fraction operator -(Fraction a, Fraction b) => a + (-b);

        public static Fraction operator *(Fraction a, Fraction b) =>
            new Fraction(a.num * b.num, a.den * b.den).Reduce();

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.num == 0)
                throw new DivideByZeroException("Ділення на нульовий дріб");
            return new Fraction(a.num * b.den, a.den * b.num).Reduce();
        }

        // ----- порівняння -----
        // a/b ? c/d  <=>  a*d ? c*b  (знаменники додатні)
        public int CompareTo(Fraction other) => (num * other.den).CompareTo(other.num * den);

        public static bool operator >(Fraction a, Fraction b) => a.CompareTo(b) > 0;
        public static bool operator <(Fraction a, Fraction b) => a.CompareTo(b) < 0;
        public static bool operator >=(Fraction a, Fraction b) => a.CompareTo(b) >= 0;
        public static bool operator <=(Fraction a, Fraction b) => a.CompareTo(b) <= 0;

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (a is null || b is null) return a is null && b is null;
            return a.CompareTo(b) == 0;
        }

        public static bool operator !=(Fraction a, Fraction b) => !(a == b);

        // ----- приведення до десяткового дробу -----
        public static explicit operator double(Fraction f) => (double)f.num / f.den;

        public override bool Equals(object obj) => obj is Fraction f && this == f;

        public override int GetHashCode()
        {
            Fraction r = Reduce();
            return HashCode.Combine(r.num, r.den);
        }

        public override string ToString() => $"{num}/{den}";
    }
}
