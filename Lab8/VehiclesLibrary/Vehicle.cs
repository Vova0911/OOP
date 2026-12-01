using System;

namespace VehiclesLibrary
{
    /// <summary>
    /// Базовий клас - транспортний засіб (машина).
    /// </summary>
    public class Vehicle
    {
        protected string brand;      // марка
        protected double mileage;    // пробіг, км
        protected int power;         // потужність двигуна, к.с.
        protected int cylinders;     // кількість циліндрів

        public string Brand
        {
            get => brand;
            set => brand = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Марка не задана")
                : value.Trim();
        }

        public double Mileage
        {
            get => mileage;
            set => mileage = value >= 0
                ? value
                : throw new ArgumentException("Пробіг не може бути від'ємним");
        }

        public int Power
        {
            get => power;
            set => power = value > 0 && value <= 2000
                ? value
                : throw new ArgumentException("Потужність має бути в межах 1..2000 к.с.");
        }

        public int Cylinders
        {
            get => cylinders;
            set => cylinders = value >= 1 && value <= 16
                ? value
                : throw new ArgumentException("Кількість циліндрів має бути від 1 до 16");
        }

        public Vehicle()
        {
            brand = "Невідома";
            mileage = 0;
            power = 100;
            cylinders = 4;
        }

        public Vehicle(string brand, int power) : this(brand, 0, power, 4)
        {
        }

        public Vehicle(string brand, double mileage, int power, int cylinders)
        {
            Brand = brand;
            Mileage = mileage;
            Power = power;
            Cylinders = cylinders;
        }

        // конструктор копіювання
        public Vehicle(Vehicle other)
        {
            brand = other.brand;
            mileage = other.mileage;
            power = other.power;
            cylinders = other.cylinders;
        }

        // зміна потужності на задану величину (наприклад, після тюнінгу)
        public void ChangePower(int delta)
        {
            Power = power + delta;
        }

        // збільшення пробігу після поїздки
        public void AddMileage(double kilometers)
        {
            if (kilometers < 0)
                throw new ArgumentException("Пробіг може лише збільшуватися");
            Mileage = mileage + kilometers;
        }

        // встановлення пробігу (наприклад, після заміни одометра)
        public void SetMileage(double kilometers)
        {
            Mileage = kilometers;
        }

        // віртуальний метод - виводить усю інформацію про об'єкт
        public virtual void ShowInfo()
        {
            Console.WriteLine($"{GetType().Name,-8}| {brand,-16}| пробіг {mileage,8:0} км | " +
                              $"{power,4} к.с. | циліндрів: {cylinders}");
        }

        // ---------- порівняння ----------

        public static int CompareByPower(Vehicle a, Vehicle b) => a.power.CompareTo(b.power);

        public static int CompareByMileage(Vehicle a, Vehicle b) => a.mileage.CompareTo(b.mileage);

        public bool IsMorePowerfulThan(Vehicle other) => power > other.power;

        public override bool Equals(object obj)
        {
            return obj is Vehicle v && v.GetType() == GetType() && v.brand == brand &&
                   v.mileage == mileage && v.power == power && v.cylinders == cylinders;
        }

        public override int GetHashCode() => HashCode.Combine(brand, mileage, power, cylinders);

        public override string ToString() => $"{brand} ({power} к.с., {mileage:0} км)";
    }
}
