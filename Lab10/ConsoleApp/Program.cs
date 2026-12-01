using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using SimpleClassLibrary;

namespace ConsoleApp
{
    class Program
    {
        // ==================== Завдання 1. Stack ====================

        static void PrintStack(Stack stack)
        {
            // перебір стека йде від вершини до дна
            Console.Write($"  вершина -> ");
            foreach (object o in stack)
                Console.Write($"{o}({o.GetType().Name}) ");
            Console.WriteLine($"  [Count = {stack.Count}]");
        }

        static void StackDemo()
        {
            // 1) створення об'єкта колекції
            Stack stack = new Stack();

            // 2) додавання елементів різних типів - метод Push кладе елемент на вершину
            stack.Push("перший");
            stack.Push(10);
            stack.Push(2.75);
            stack.Push("останній");
            stack.Push(-4);
            Console.WriteLine("Після Push(\"перший\"), Push(10), Push(2.75), Push(\"останній\"), Push(-4):");
            PrintStack(stack);

            // 3) пошук: Peek - перегляд вершини без вилучення, Contains - пошук значення
            Console.WriteLine($"  Peek() = {stack.Peek()}");
            Console.WriteLine($"  Contains(2.75) = {stack.Contains(2.75)}, " +
                              $"Contains(\"перший\") = {stack.Contains("перший")}, " +
                              $"Contains(100) = {stack.Contains(100)}");

            // вилучення: Pop знімає елемент з вершини (принцип LIFO)
            object top = stack.Pop();
            object second = stack.Pop();
            Console.WriteLine($"  Pop() -> {top}, Pop() -> {second}");
            PrintStack(stack);

            // обробка елементів за типом
            int ints = 0, doubles = 0, strings = 0;
            foreach (object o in stack)
            {
                switch (o)
                {
                    case int: ints++; break;
                    case double: doubles++; break;
                    case string: strings++; break;
                }
            }
            Console.WriteLine($"  int: {ints}, double: {doubles}, string: {strings}");

            // 4) кількість та масив елементів
            object[] copy = stack.ToArray();
            Console.WriteLine($"  Count = {stack.Count}, ToArray(): {string.Join(", ", copy)}");

            // 5) очищення колекції
            stack.Clear();
            Console.WriteLine($"  Після Clear(): Count = {stack.Count}");

            // узагальнений варіант Stack<T> для порівняння
            Stack<int> history = new Stack<int>(new[] { 1, 2, 3 });
            history.Push(4);
            Console.WriteLine($"\nStack<int>: {string.Join(" ", history)}, " +
                              $"TryPop: {history.TryPop(out int last)} ({last}), Count = {history.Count}");
        }

        // ==================== Завдання 2. Dictionary ====================

        static Dictionary<string, Product> BuildCatalog()
        {
            Currency uah = new Currency();
            Currency eur = new Currency("EUR", 47.8);

            // 1) створення словника: ключ - артикул товару
            var catalog = new Dictionary<string, Product>
            {
                ["A-101"] = new Product("Йогурт полуничний", 32.4, uah, 80, "Молочна долина",
                                        0.3, 21, ShelfLifeUnit.Days),
                ["A-102"] = new Product("Кава мелена 250 г", 189.9, uah, 150, "Галицька кава",
                                        0.25, 18, ShelfLifeUnit.Months)
            };

            // 2) додавання методом Add
            catalog.Add("B-205", new Product("Мед гречаний", 6.5, eur, 40, "Пасіка Поділля",
                                             0.5, 2, ShelfLifeUnit.Years));
            catalog.Add("B-206", new Product("Сир пармезан", 32.5, eur, 20, "Італ Фуд",
                                             1.2, 6, ShelfLifeUnit.Months));
            return catalog;
        }

        static void PrintCatalog(Dictionary<string, Product> catalog)
        {
            foreach (var (code, p) in catalog)
            {
                Console.WriteLine($"  {code}: {p.Name,-18} {p.GetPriceInUAH(),8:0.00} грн  " +
                                  $"{p.Quantity,4} шт.  придатний {p.ShelfLifeDays,4:0} діб");
            }
        }

        static void DictionaryDemo()
        {
            var catalog = BuildCatalog();
            Console.WriteLine("Створено каталог (ініціалізатор + Add):");
            PrintCatalog(catalog);

            // повторний ключ
            try
            {
                catalog.Add("A-101", new Product());
            }
            catch (ArgumentException)
            {
                Console.WriteLine("  Add(\"A-101\") повторно -> ArgumentException (ключ уже існує)");
            }

            // 3) пошук
            Console.WriteLine($"\n  ContainsKey(\"B-205\") = {catalog.ContainsKey("B-205")}");
            Console.WriteLine($"  catalog[\"A-102\"].Name = {catalog["A-102"].Name}");
            Console.WriteLine(catalog.TryGetValue("C-999", out Product missing)
                ? $"  Знайдено {missing.Name}"
                : "  TryGetValue(\"C-999\") = False - товару з таким артикулом немає");

            Console.WriteLine("  Товари з терміном придатності менше місяця:");
            foreach (var pair in catalog)
                if (pair.Value.ShelfLifeMonths < 1)
                    Console.WriteLine($"    {pair.Key} - {pair.Value.Name}");

            // зміна значення та вилучення
            catalog["A-101"].Quantity -= 30;
            bool removed = catalog.Remove("B-206");
            Console.WriteLine($"\n  Продано 30 йогуртів; Remove(\"B-206\") = {removed}");
            PrintCatalog(catalog);

            // 4) кількість елементів
            Console.WriteLine($"\n  Count = {catalog.Count}, артикули: {string.Join(", ", catalog.Keys)}");

            // 5) очищення
            catalog.Clear();
            Console.WriteLine($"  Після Clear(): Count = {catalog.Count}");
        }

        static void FindByCode()
        {
            var catalog = BuildCatalog();
            Console.Write($"Артикул ({string.Join(", ", catalog.Keys)}): ");
            string code = Console.ReadLine().Trim().ToUpper();
            if (catalog.TryGetValue(code, out Product p))
            {
                Console.WriteLine("  " + p);
                Console.WriteLine($"  Ціна в гривнях: {p.GetPriceInUAH():0.00}, " +
                                  $"термін: {p.ShelfLifeDays:0} діб = {p.ShelfLifeMonths:0.#} міс. = " +
                                  $"{p.ShelfLifeYears:0.##} р.");
            }
            else
            {
                Console.WriteLine($"  Товар з артикулом {code} не знайдено");
            }
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int item;
            do
            {
                Console.WriteLine();
                Console.WriteLine("------------ Головне меню ------------");
                Console.WriteLine(" 1. Клас Stack (string, double, int)");
                Console.WriteLine(" 2. Клас Dictionary<string, Product>");
                Console.WriteLine(" 3. Пошук товару за артикулом");
                Console.WriteLine(" 0. Завершити");
                Console.Write("Оберіть пункт меню: ");
                if (!int.TryParse(Console.ReadLine(), out item) || item < 0 || item > 3)
                {
                    Console.WriteLine("  ! Невірний пункт меню");
                    item = -1;
                    continue;
                }
                Console.WriteLine();

                switch (item)
                {
                    case 1: StackDemo(); break;
                    case 2: DictionaryDemo(); break;
                    case 3: FindByCode(); break;
                }
            } while (item != 0);

            Console.WriteLine("Програму завершено.");
        }
    }
}
