using System;
using System.Globalization;

namespace ConsoleApp
{
    /// <summary>
    /// Методи для безпечного читання даних з клавіатури.
    /// </summary>
    public static class InputHelper
    {
        public static string GetText(string message)
        {
            string text;
            do
            {
                Console.Write(message);
                text = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(text))
                    Console.WriteLine("  ! Значення не може бути порожнім, повторіть введення");
            } while (string.IsNullOrEmpty(text));
            return text;
        }

        public static int GetInt(string message, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                string text = GetText(message);
                if (int.TryParse(text, out int result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"  ! Потрібне ціле число в діапазоні [{min}; {max}]");
            }
        }

        public static double GetDouble(string message, double min = double.MinValue,
                                       double max = double.MaxValue)
        {
            while (true)
            {
                string text = GetText(message).Replace(',', '.');
                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture,
                                    out double result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"  ! Потрібне число в діапазоні [{min}; {max}]");
            }
        }
    }
}
