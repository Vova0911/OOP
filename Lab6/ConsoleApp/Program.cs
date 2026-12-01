using System;
using System.Text;

namespace ConsoleApp
{
    class Program
    {
        static Product[] products = new Product[0];

        // Формування масиву товарів з клавіатури
        static Product[] InputProducts()
        {
            int count = InputHelper.GetInt("Скільки товарів ввести? ", 1, 50);
            Product[] list = new Product[count];

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n  Товар {i + 1} з {count}");
                string name = InputHelper.GetText("  Назва: ");
                string producer = InputHelper.GetText("  Виробник: ");
                string curName = InputHelper.GetText("  Валюта ціни (UAH, USD, EUR...): ").ToUpper();
                double rate = curName == "UAH"
                    ? 1.0
                    : InputHelper.GetDouble($"  Курс {curName} (грн за 1 од.): ", 0.0001, 100000);
                double price = InputHelper.GetDouble($"  Ціна за одиницю, {curName}: ", 0, 1e9);
                int quantity = InputHelper.GetInt("  Кількість на складі: ", 0, 1000000);
                double weight = InputHelper.GetDouble("  Вага одиниці, кг: ", 0.001, 100000);

                Currency currency = new Currency(curName, rate);
                list[i] = new Product(name, price, currency, quantity, producer, weight);
            }
            return list;
        }

        // Виведення одного товару
        static void PrintProduct(Product p)
        {
            Console.WriteLine(p);
        }

        // Виведення всього масиву
        static void PrintProducts(Product[] list)
        {
            if (list.Length == 0)
            {
                Console.WriteLine("Список товарів порожній - спочатку виконайте пункт 1.");
                return;
            }
            int number = 1;
            foreach (Product p in list)
            {
                Console.Write($"{number++}) ");
                PrintProduct(p);
            }
        }

        static void PrintPricesInUAH(Product[] list)
        {
            Console.WriteLine($"{"Товар",-18}|{"Ціна",12} |{"Курс",9} |{"Ціна, грн",12}");
            Console.WriteLine(new string('-', 57));
            foreach (Product p in list)
            {
                Console.WriteLine($"{p.Name,-18}|{p.Price,8:0.00} {p.Cost.Name} |" +
                                  $"{p.Cost.ExRate,9:0.00} |{p.GetPriceInUAH(),12:0.00}");
            }
        }

        static void PrintWeights(Product[] list)
        {
            foreach (Product p in list)
            {
                Console.WriteLine($"{p.Name,-18} {p.Weight,8:0.###} кг = " +
                                  $"{p.GetWeightInPounds(),8:0.###} lb");
            }
        }

        static void ShowConstructors()
        {
            Currency usd = new Currency("USD", 41.25);
            Console.WriteLine("Currency(): " + new Currency());
            Console.WriteLine("Currency(name): " + new Currency("UAH"));
            Console.WriteLine("Currency(name, rate): " + usd);
            Console.WriteLine();

            Product a = new Product();
            Product b = new Product("Флешка 64 ГБ", 9.5, usd);
            Product c = new Product("Мишка бездротова", 18, usd, 40, "ТехноЛюкс", 0.09);
            Product d = new Product(c);

            Console.WriteLine("Product()                      -> " + a);
            Console.WriteLine("Product(name, price, cost)     -> " + b);
            Console.WriteLine("Product(усі 6 параметрів)      -> " + c);

            d.Quantity = 5;
            d.Cost.ExRate = 45;
            Console.WriteLine("\nКопію змінено (кількість 5, курс 45):");
            Console.WriteLine($"  копія:    {d}, ціна {d.GetPriceInUAH():0.00} грн");
            Console.WriteLine($"  оригінал: {c}, ціна {c.GetPriceInUAH():0.00} грн");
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
                Console.WriteLine(" 1. Ввести товари");
                Console.WriteLine(" 2. Показати всі товари");
                Console.WriteLine(" 3. Показати товар за номером");
                Console.WriteLine(" 4. Ціни в гривнях - GetPriceInUAH()");
                Console.WriteLine(" 5. Вага у фунтах - GetWeightInPounds()");
                Console.WriteLine(" 6. Перевірка конструкторів");
                Console.WriteLine(" 0. Завершити");
                item = InputHelper.GetInt("Оберіть пункт меню: ", 0, 6);
                Console.WriteLine();

                if (item >= 2 && item <= 5 && products.Length == 0)
                {
                    Console.WriteLine("Список товарів порожній - спочатку виконайте пункт 1.");
                    continue;
                }

                switch (item)
                {
                    case 1: products = InputProducts(); break;
                    case 2: PrintProducts(products); break;
                    case 3:
                        int n = InputHelper.GetInt($"Номер товару (1..{products.Length}): ",
                                                   1, products.Length);
                        PrintProduct(products[n - 1]);
                        break;
                    case 4: PrintPricesInUAH(products); break;
                    case 5: PrintWeights(products); break;
                    case 6: ShowConstructors(); break;
                }
            } while (item != 0);

            Console.WriteLine("Програму завершено.");
        }
    }
}
