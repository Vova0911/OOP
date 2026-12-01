using System;

namespace SimpleClassLibrary
{
    /// <summary>
    /// Валюта, у якій задається вартість товару.
    /// </summary>
    public class Currency
    {
        protected string name;     // назва валюти
        protected double exRate;   // курс: скільки гривень за 1 одиницю валюти

        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Назва валюти не задана")
                : value.Trim();
        }

        public double ExRate
        {
            get => exRate;
            set => exRate = value > 0
                ? value
                : throw new ArgumentException("Курс валюти повинен бути додатним");
        }

        // конструктор без параметрів - гривня
        public Currency()
        {
            name = "UAH";
            exRate = 1.0;
        }

        // конструктор з назвою: курс 1 (національна валюта)
        public Currency(string name) : this(name, 1.0)
        {
        }

        // конструктор з назвою та курсом
        public Currency(string name, double exRate)
        {
            Name = name;
            ExRate = exRate;
        }

        // конструктор копіювання
        public Currency(Currency source)
        {
            name = source.name;
            exRate = source.exRate;
        }

        public override string ToString() => $"{name} (курс {exRate:0.00##} грн)";
    }
}
