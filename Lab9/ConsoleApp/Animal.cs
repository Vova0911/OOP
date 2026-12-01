using System;
using System.Collections;

namespace ConsoleApp
{
    // Клас "Тварина"
    public class Animal : IComparable
    {
        public string Name { get; set; }     // назва
        public double Weight { get; set; }   // вага, кг
        public double Height { get; set; }   // зріст (висота в холці), см

        public Animal(string name, double weight, double height)
        {
            Name = name;
            Weight = weight;
            Height = height;
        }

        // 2.1 IComparable - порівняння за вагою
        public int CompareTo(object obj)
        {
            if (obj is not Animal other)
                throw new ArgumentException("Можна порівнювати лише тварин");
            return Weight.CompareTo(other.Weight);
        }

        // 2.2 IComparer: спочатку за вагою, а при однаковій вазі - за зростом
        public class WeightThenHeightComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                Animal a = (Animal)x, b = (Animal)y;
                int byWeight = a.Weight.CompareTo(b.Weight);
                return byWeight != 0 ? byWeight : a.Height.CompareTo(b.Height);
            }
        }

        // 2.2 IComparer: лише за зростом
        public class HeightComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                return ((Animal)x).Height.CompareTo(((Animal)y).Height);
            }
        }

        public override string ToString() => $"{Name,-18} {Weight,8:0.##} кг {Height,7:0.#} см";
    }
}
