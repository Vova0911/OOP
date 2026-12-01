using System;
using System.Collections;

namespace ConsoleApp
{
    // 2.3 Колекція тварин з реалізацією IEnumerable.
    // foreach повертає тварин у порядку зростання ваги.
    public class Zoo : IEnumerable
    {
        private readonly Animal[] animals;

        public Zoo(params Animal[] animals)
        {
            this.animals = animals;
        }

        public int Count => animals.Length;

        public IEnumerator GetEnumerator()
        {
            Animal[] ordered = (Animal[])animals.Clone();
            Array.Sort(ordered);                 // сортування через IComparable (за вагою)
            foreach (Animal a in ordered)
                yield return a;                  // компілятор сам створює IEnumerator
        }
    }
}
