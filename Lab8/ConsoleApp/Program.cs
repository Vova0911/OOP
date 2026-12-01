using System;
using System.Text;
using VehiclesLibrary;

namespace ConsoleApp
{
    class Program
    {
        static Vehicle[] garage =
        {
            new Car("Skoda Octavia", 87000, 150, 4, 4),
            new Lorry("MAN TGS", 312000, 400, 6, 18),
            new Car("Toyota Camry", 45500, 181, 4, 4),
            new Lorry("Iveco Daily", 128000, 160, 4, 3.5)
        };

        static int ReadChoice(int max)
        {
            while (true)
            {
                Console.Write("Оберіть пункт меню: ");
                if (int.TryParse(Console.ReadLine(), out int n) && n >= 0 && n <= max)
                    return n;
                Console.WriteLine($"  ! Введіть число від 0 до {max}");
            }
        }

        // поліморфний виклик ShowInfo() для масиву похідних об'єктів
        static void ShowGarage()
        {
            foreach (Vehicle v in garage)
                v.ShowInfo();
        }

        static void ChangeDemo()
        {
            Car car = (Car)garage[0];
            Lorry lorry = (Lorry)garage[1];

            Console.WriteLine("Початковий стан:");
            car.ShowInfo();
            lorry.ShowInfo();

            car.AddMileage(1250);         // поїздка
            car.ChangePower(20);          // чіп-тюнінг
            car.ChangePassengers(2);      // демонтовано задні сидіння
            lorry.AddMileage(3400);
            lorry.ChangeLoadCapacity(6);  // додано причіп

            Console.WriteLine("\nПісля AddMileage, ChangePower, ChangePassengers, ChangeLoadCapacity:");
            car.ShowInfo();
            lorry.ShowInfo();

            try
            {
                car.AddMileage(-100);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nAddMileage(-100): {ex.Message}");
            }
        }

        static void CompareDemo()
        {
            Vehicle a = garage[0], b = garage[2];
            Console.WriteLine($"{a.Brand} потужніший за {b.Brand}: {a.IsMorePowerfulThan(b)}");
            Console.WriteLine($"CompareByMileage({a.Brand}, {b.Brand}) = " +
                              $"{Vehicle.CompareByMileage(a, b)}");

            // сортування копії масиву за потужністю методом порівняння
            Vehicle[] sorted = (Vehicle[])garage.Clone();
            Array.Sort(sorted, Vehicle.CompareByPower);
            Console.WriteLine("\nМашини за зростанням потужності:");
            foreach (Vehicle v in sorted)
                Console.WriteLine("  " + v);

            Lorry copy = new Lorry((Lorry)garage[3]);
            Console.WriteLine($"\nКопія {copy.Brand} == оригінал: {copy.Equals(garage[3])}");
            copy.ChangeLoadCapacity(0.5);
            Console.WriteLine($"Після зміни вантажопідйомності копії: {copy.Equals(garage[3])}");
            Console.WriteLine($"Car == Lorry: {garage[0].Equals(garage[1])}");
        }

        static void ConstructorsDemo()
        {
            Vehicle[] list =
            {
                new Vehicle(),
                new Vehicle("ЗАЗ Ланос", 86),
                new Vehicle("Renault Logan", 150000, 90, 4),
                new Car(),
                new Car("Kia Rio", 123, 4),
                new Lorry(),
                new Lorry("Volvo FH", 500, 25)
            };
            foreach (Vehicle v in list)
                v.ShowInfo();

            Car original = new Car("Mazda 6", 20000, 165, 4, 4);
            Car clone = new Car(original);
            clone.ChangePower(-15);
            Console.WriteLine("\nОригінал і копія після ChangePower(-15) у копії:");
            original.ShowInfo();
            clone.ShowInfo();
        }

        static void FractionDemo()
        {
            Fraction f1 = new Fraction(2, 3);
            Fraction f2 = new Fraction(5, 8);
            Fraction f3 = new Fraction(12, 55);
            Fraction f4 = new Fraction(3);          // 3/1
            Fraction f5 = new Fraction();           // 0/1
            Fraction f6 = new Fraction(f1);         // копія
            Fraction f7 = new Fraction(18, -48);

            Console.WriteLine($"Створено: f1={f1}  f2={f2}  f3={f3}  f4={f4}  f5={f5}  " +
                              $"f6(копія f1)={f6}  f7={f7}");
            Console.WriteLine($"Скорочення f7: {f7.Reduce()}");
            Console.WriteLine();
            Console.WriteLine($"+f1 = {+f1}      -f1 = {-f1}");
            Console.WriteLine($"f1 + f2 = {f1 + f2}");
            Console.WriteLine($"f1 - f2 = {f1 - f2}");
            Console.WriteLine($"f1 * f2 = {f1 * f2}");
            Console.WriteLine($"f1 / f2 = {f1 / f2}");
            Console.WriteLine($"f3 * f4 = {f3 * f4}");
            Console.WriteLine();
            Console.WriteLine($"f1 > f2: {f1 > f2}   f1 < f2: {f1 < f2}   f1 >= f6: {f1 >= f6}");
            Console.WriteLine($"f2 <= f1: {f2 <= f1}   f1 == f6: {f1 == f6}   f1 != f2: {f1 != f2}");
            Console.WriteLine($"4/6 == 2/3: {new Fraction(4, 6) == f1}");
            Console.WriteLine();
            Console.WriteLine($"(double){f2} = {(double)f2}");
            Console.WriteLine($"(double){f3} = {(double)f3:0.######}");

            try
            {
                Console.WriteLine(f1 / f5);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"f1 / f5: {ex.Message}");
            }
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            int item;
            do
            {
                Console.WriteLine();
                Console.WriteLine("------------ Головне меню ------------");
                Console.WriteLine(" 1. Масив машин - віртуальний ShowInfo()");
                Console.WriteLine(" 2. Зміна пробігу, потужності, пасажирів, вантажопідйомності");
                Console.WriteLine(" 3. Порівняння машин");
                Console.WriteLine(" 4. Перевірка конструкторів");
                Console.WriteLine(" 5. Клас Fraction");
                Console.WriteLine(" 0. Завершити");
                item = ReadChoice(5);
                Console.WriteLine();

                switch (item)
                {
                    case 1: ShowGarage(); break;
                    case 2: ChangeDemo(); break;
                    case 3: CompareDemo(); break;
                    case 4: ConstructorsDemo(); break;
                    case 5: FractionDemo(); break;
                }
            } while (item != 0);

            Console.WriteLine("Програму завершено.");
        }
    }
}
