using System;
using System.Text;
using I = ConsoleApp.Interfaces;
using A = ConsoleApp.Abstract;

namespace ConsoleApp
{
    class Program
    {
        static Animal[] CreateAnimals() => new[]
        {
            new Animal("Коза", 34, 70),
            new Animal("Поні", 180, 105),
            new Animal("Кіт", 4.5, 25),
            new Animal("Вівчарка", 34, 62),
            new Animal("Кенгуру", 66, 150),
            new Animal("Кролик", 2.3, 20),
        };

        static void Print(Animal[] animals)
        {
            for (int i = 0; i < animals.Length; i++)
                Console.WriteLine($"  {i + 1}. {animals[i]}");
        }

        static void Task1Interface()
        {
            I.IShape[] shapes =
            {
                new I.Circle(2.5),
                new I.Triangle(3, 4, 5),
                new I.Square(4),
                new I.Triangle(6, 6, 6)
            };

            double sum = 0;
            foreach (I.IShape s in shapes)
            {
                Console.WriteLine($"  {s,-24} S = {s.GetArea(),8:0.###}");
                sum += s.GetArea();
            }
            Console.WriteLine($"  Загальна площа: {sum:0.###}");

            try
            {
                I.IShape wrong = new I.Triangle(1, 2, 10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("  Помилка: " + ex.Message);
            }
        }

        static void Task1Abstract()
        {
            A.Shape[] shapes =
            {
                new A.Circle(2.5),
                new A.Triangle(3, 4, 5),
                new A.Square(4),
                new A.Triangle(6, 6, 6)
            };
            foreach (A.Shape s in shapes)
                s.Print();   // метод, реалізований в абстрактному класі
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Animal[] animals = CreateAnimals();

            int item;
            do
            {
                Console.WriteLine();
                Console.WriteLine("------------ Головне меню ------------");
                Console.WriteLine(" 1. Фігури: інтерфейс IShape");
                Console.WriteLine(" 2. Фігури: абстрактний клас Shape");
                Console.WriteLine(" 3. Масив тварин");
                Console.WriteLine(" 4. Сортування за вагою (IComparable)");
                Console.WriteLine(" 5. Сортування за вагою і зростом (IComparer)");
                Console.WriteLine(" 6. Перебір колекції Zoo (IEnumerable)");
                Console.WriteLine(" 0. Завершити");
                Console.Write("Оберіть пункт меню: ");
                if (!int.TryParse(Console.ReadLine(), out item) || item < 0 || item > 6)
                {
                    Console.WriteLine("  ! Невірний пункт меню");
                    item = -1;
                    continue;
                }
                Console.WriteLine();

                switch (item)
                {
                    case 1:
                        Task1Interface();
                        break;
                    case 2:
                        Task1Abstract();
                        break;
                    case 3:
                        animals = CreateAnimals();
                        Print(animals);
                        break;
                    case 4:
                        Array.Sort(animals);
                        Console.WriteLine("За вагою (Animal.CompareTo):");
                        Print(animals);
                        break;
                    case 5:
                        Array.Sort(animals, new Animal.WeightThenHeightComparer());
                        Console.WriteLine("За вагою, при однаковій вазі - за зростом:");
                        Print(animals);
                        Array.Sort(animals, new Animal.HeightComparer());
                        Console.WriteLine("\nЛише за зростом:");
                        Print(animals);
                        break;
                    case 6:
                        Zoo zoo = new Zoo(CreateAnimals());
                        Console.WriteLine($"У зоопарку {zoo.Count} тварин (foreach, за вагою):");
                        int k = 1;
                        foreach (Animal a in zoo)
                            Console.WriteLine($"  {k++}. {a}");
                        break;
                }
            } while (item != 0);

            Console.WriteLine("Програму завершено.");
        }
    }
}
