using System;

namespace VehiclesLibrary
{
    /// <summary>
    /// Легковий автомобіль - похідний клас від Vehicle.
    /// </summary>
    public class Car : Vehicle
    {
        protected int passengers;   // кількість пасажирських місць

        public int Passengers
        {
            get => passengers;
            set => passengers = value >= 1 && value <= 8
                ? value
                : throw new ArgumentException("Кількість пасажирів має бути від 1 до 8");
        }

        public Car() : base()
        {
            passengers = 4;
        }

        public Car(string brand, int power, int passengers) : base(brand, power)
        {
            Passengers = passengers;
        }

        public Car(string brand, double mileage, int power, int cylinders, int passengers)
            : base(brand, mileage, power, cylinders)
        {
            Passengers = passengers;
        }

        public Car(Car other) : base(other)
        {
            passengers = other.passengers;
        }

        // зміна кількості пасажирів
        public void ChangePassengers(int newCount)
        {
            Passengers = newCount;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"{"",8}| пасажирів: {passengers}");
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj) && ((Car)obj).passengers == passengers;
        }

        public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), passengers);
    }
}
