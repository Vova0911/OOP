using System;

namespace ConsoleApp.Interfaces
{
    // Інтерфейс плоскої фігури
    public interface IShape
    {
        double GetArea();   // повертає площу фігури
    }

    // Коло: S = π·r²
    public class Circle : IShape
    {
        public double R { get; }

        public Circle(double r)
        {
            R = r > 0 ? r : throw new ArgumentException("Радіус має бути > 0");
        }

        public double GetArea() => Math.PI * R * R;

        public override string ToString() => $"Коло, r = {R}";
    }

    // Трикутник за трьома сторонами: формула Герона
    public class Triangle : IShape
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public Triangle(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0 || a + b <= c || a + c <= b || b + c <= a)
                throw new ArgumentException($"Трикутник зі сторонами {a}, {b}, {c} не існує");
            A = a;
            B = b;
            C = c;
        }

        public double GetArea()
        {
            double p = (A + B + C) / 2;   // півпериметр
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }

        public override string ToString() => $"Трикутник, {A}-{B}-{C}";
    }

    // Квадрат: S = a²
    public class Square : IShape
    {
        public double Side { get; }

        public Square(double side)
        {
            Side = side > 0 ? side : throw new ArgumentException("Сторона має бути > 0");
        }

        public double GetArea() => Side * Side;

        public override string ToString() => $"Квадрат, a = {Side}";
    }
}
