using System.Globalization;

namespace Practice.Oop;

/// <summary>
/// Ввод данных о товаре с консоли.
/// </summary>
public static class ProductConsoleReader
{
    private const string DateFormat = "dd.MM.yyyy";

    /// <summary>
    /// Запрашивает данные о товаре, пока они не будут введены корректно.
    /// </summary>
    /// <returns>Созданный товар.</returns>
    public static Product Read()
    {
        while (true)
        {
            var name = ReadText("Наименование: ");
            var manufacturer = ReadText("Производитель: ");
            var price = ReadDecimal("Цена, руб.: ");
            var shelfLifeDays = ReadInt("Срок годности, дней: ");
            var productionDate = ReadDate($"Дата производства ({DateFormat}): ");

            try
            {
                return new Product(name, manufacturer, price, shelfLifeDays, productionDate);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine("Введите данные заново.");
                Console.WriteLine();
            }
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Значение не может быть пустым. Попробуйте ещё раз.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Введите число, например 94,50.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (DateTime.TryParseExact(
                input,
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var value))
            {
                return value;
            }

            Console.WriteLine($"Введите дату в формате {DateFormat}.");
        }
    }
}