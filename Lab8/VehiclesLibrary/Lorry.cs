using System;

namespace VehiclesLibrary
{
    /// <summary>
    /// Вантажівка - похідний клас від Vehicle.
    /// </summary>
    public class Lorry : Vehicle
    {
        protected double loadCapacity;   // вантажопідйомність, т

        public double LoadCapacity
        {
            get => loadCapacity;
            set => loadCapacity = value > 0 && value <= 100
                ? value
                : throw new ArgumentException("Вантажопідйомність має бути в межах (0; 100] т");
        }

        public Lorry() : base()
        {
            loadCapacity = 1.5;
        }

        public Lorry(string brand, int power, double loadCapacity) : base(brand, power)
        {
            LoadCapacity = loadCapacity;
        }

        public Lorry(string brand, double mileage, int power, int cylinders, double loadCapacity)
            : base(brand, mileage, power, cylinders)
        {
            LoadCapacity = loadCapacity;
        }

        public Lorry(Lorry other) : base(other)
        {
            loadCapacity = other.loadCapacity;
        }

        // зміна вантажопідйомності (наприклад, після встановлення причепа)
        public void ChangeLoadCapacity(double delta)
        {
            LoadCapacity = loadCapacity + delta;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();   // поля базового класу
            Console.WriteLine($"{"",8}| вантажопідйомність: {loadCapacity} т");
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj) && ((Lorry)obj).loadCapacity == loadCapacity;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), loadCapacity);
    }
}
