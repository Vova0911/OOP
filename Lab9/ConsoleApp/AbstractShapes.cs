using System;

namespace ConsoleApp.Abstract
{
    // Абстрактний базовий клас фігури
    public abstract class Shape
    {
        private static int created = 0;   // лічильник створених фігур (спільний стан)

        protected Shape(string title)
        {
            Title = title;
            Id = ++created;
        }

        public string Title { get; }
        public int Id { get; }

        public abstract double GetArea();
        public abstract double GetPerimeter();

        // спільна реалізація для всіх нащадків
        public void Print()
        {
            Console.WriteLine($"#{Id} {Title,-22} S = {GetArea(),8:0.###}   P = {GetPerimeter(),7:0.###}");
        }
    }

    public class Circle : Shape
    {
        private readonly double r;

        public Circle(double r) : base($"Коло, r = {r}")
        {
            this.r = r;
        }

        public override double GetArea() => Math.PI * r * r;
        public override double GetPerimeter() => 2 * Math.PI * r;
    }

    public class Triangle : Shape
    {
        private readonly double a, b, c;

        public Triangle(double a, double b, double c) : base($"Трикутник, {a}-{b}-{c}")
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public override double GetPerimeter() => a + b + c;

        public override double GetArea()
        {
            double p = GetPerimeter() / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
    }

    public class Square : Shape
    {
        private readonly double side;

        public Square(double side) : base($"Квадрат, a = {side}")
        {
            this.side = side;
        }

        public override double GetArea() => side * side;
        public override double GetPerimeter() => 4 * side;
    }
}
