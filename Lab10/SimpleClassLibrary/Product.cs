using System;

namespace SimpleClassLibrary
{
    /// <summary>
    /// Товар, що зберігається на складі.
    /// </summary>
    public class Product
    {
        // 1 фунт = 0,45359237 кг
        private const double KgPerPound = 0.45359237;
        public const int DaysInMonth = 30;
        public const int DaysInYear = 365;

        protected string name;       // назва товару
        protected double price;      // вартість одиниці товару
        protected Currency cost;     // валюта, у якій задано вартість
        protected int quantity;      // кількість на складі
        protected string producer;   // компанія-виробник
        protected double weight;     // вага одиниці товару, кг
        protected double shelfLife;  // термін придатності, доби

        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Назва товару не задана")
                : value.Trim();
        }

        public double Price
        {
            get => price;
            set => price = value >= 0
                ? value
                : throw new ArgumentException("Ціна не може бути від'ємною");
        }

        public Currency Cost
        {
            get => cost;
            set => cost = value ?? new Currency();
        }

        public int Quantity
        {
            get => quantity;
            set => quantity = value >= 0
                ? value
                : throw new ArgumentException("Кількість не може бути від'ємною");
        }

        public string Producer
        {
            get => producer;
            set => producer = string.IsNullOrWhiteSpace(value) ? "невідомий" : value.Trim();
        }

        public double Weight
        {
            get => weight;
            set => weight = value > 0
                ? value
                : throw new ArgumentException("Вага повинна бути додатною");
        }

        // ---------- термін придатності в різних одиницях ----------

        public double ShelfLifeDays
        {
            get => shelfLife;
            set => shelfLife = value >= 0
                ? value
                : throw new ArgumentException("Термін придатності не може бути від'ємним");
        }

        public double ShelfLifeMonths
        {
            get => shelfLife / DaysInMonth;
            set => ShelfLifeDays = value * DaysInMonth;
        }

        public double ShelfLifeYears
        {
            get => shelfLife / DaysInYear;
            set => ShelfLifeDays = value * DaysInYear;
        }

        // конструктор без параметрів
        public Product()
        {
            name = "Без назви";
            price = 0;
            cost = new Currency();
            quantity = 0;
            producer = "невідомий";
            weight = 1;
            shelfLife = 0;
        }

        // конструктор з основними параметрами
        public Product(string name, double price, Currency cost)
            : this(name, price, cost, 0, "невідомий", 1)
        {
        }

        // конструктор без терміну придатності
        public Product(string name, double price, Currency cost,
                       int quantity, string producer, double weight)
            : this(name, price, cost, quantity, producer, weight, 0, ShelfLifeUnit.Days)
        {
        }

        // конструктор з усіма параметрами (термін придатності у вибраних одиницях)
        public Product(string name, double price, Currency cost, int quantity,
                       string producer, double weight, double shelfLife, ShelfLifeUnit unit)
        {
            Name = name;
            Price = price;
            Cost = cost;
            Quantity = quantity;
            Producer = producer;
            Weight = weight;
            SetShelfLife(shelfLife, unit);
        }

        // конструктор копіювання (валюта теж копіюється, а не передається посилання)
        public Product(Product source)
        {
            name = source.name;
            price = source.price;
            cost = new Currency(source.cost);
            quantity = source.quantity;
            producer = source.producer;
            weight = source.weight;
            shelfLife = source.shelfLife;
        }

        // встановлення терміну придатності у заданих одиницях
        public void SetShelfLife(double value, ShelfLifeUnit unit)
        {
            if (unit == ShelfLifeUnit.Days) ShelfLifeDays = value;
            else if (unit == ShelfLifeUnit.Months) ShelfLifeMonths = value;
            else if (unit == ShelfLifeUnit.Years) ShelfLifeYears = value;
            else throw new ArgumentException("Невідома одиниця вимірювання");
        }

        // отримання терміну придатності у заданих одиницях
        public double GetShelfLife(ShelfLifeUnit unit)
        {
            return unit switch
            {
                ShelfLifeUnit.Days => ShelfLifeDays,
                ShelfLifeUnit.Months => ShelfLifeMonths,
                ShelfLifeUnit.Years => ShelfLifeYears,
                _ => throw new ArgumentException("Невідома одиниця вимірювання")
            };
        }

        // ціна одиниці товару в гривнях
        public double GetPriceInUAH()
        {
            return price * cost.ExRate;
        }

        // вага одиниці товару у фунтах
        public double GetWeightInPounds()
        {
            return weight / KgPerPound;
        }

        public override string ToString()
        {
            return $"\"{name}\" ({producer}): {price:0.00} {cost.Name} за шт., " +
                   $"на складі {quantity} шт., вага {weight:0.###} кг, " +
                   $"придатний {shelfLife:0.#} діб";
        }
    }
}
