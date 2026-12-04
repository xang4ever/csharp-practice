using Practice.StoreAnalytics.Models;

namespace Practice.StoreAnalytics.Data;

/// <summary>
/// Фабрика тестовых данных с фиксированными значениями.
/// </summary>
/// <remarks>
/// Названия товаров реальные, а цены приблизительные: данные нужны только для учебных целей.
/// </remarks>
public static class TestDataFactory
{
    /// <summary>
    /// Создаёт список категорий.
    /// </summary>
    /// <returns>Список категорий.</returns>
    public static List<Category> CreateCategories()
    {
        return new List<Category>
        {
            new(1, "Игровые ПК и Периферия"),
            new(2, "Гаджеты"),
            new(3, "Стритвир"),
            new(4, "Гикмерч и конструкторы"),
            new(5, "VR")
        };
    }

    /// <summary>
    /// Создаёт список поставщиков.
    /// </summary>
    /// <returns>Список поставщиков.</returns>
    public static List<Supplier> CreateSuppliers()
    {
        return new List<Supplier>
        {
            new(1, "CyberPC", 4.9m),
            new(2, "NeoTrix", 4.5m),
            new(3, "MisterGadget", 4.2m),
            new(4, "Подмост", 4.0m),
            new(5, "ГикХаб", 4.7m),
            new(6, "Сингулярность", 3.4m)
        };
    }

    /// <summary>
    /// Создаёт список товаров.
    /// </summary>
    /// <returns>Список товаров.</returns>
    public static List<Product> CreateProducts()
    {
        return new List<Product>
        {
            new(1, "Ноутбук ASUS ROG Strix G16", 1, 1, 149990m, 4, true, new DateTime(2026, 1, 10)),
            new(2, "Консоль Sony PlayStation 5 Slim", 1, 1, 59990m, 15, true, new DateTime(2026, 1, 12)),
            new(3, "Монитор LG UltraGear 27GR75Q", 1, 2, 29990m, 9, true, new DateTime(2026, 1, 15)),
            new(4, "Клавиатура Logitech G915 TKL", 1, 2, 17990m, 40, true, new DateTime(2026, 1, 18)),
            new(5, "Геймпад Sony DualSense", 1, 1, 6490m, 0, true, new DateTime(2026, 1, 20)),
            new(6, "Мышь Razer DeathAdder V3", 1, null, 8990m, 45, true, new DateTime(2026, 1, 22)),
            new(7, "Консоль Sega Mega Drive Mini", 1, 3, 7990m, 3, false, new DateTime(2025, 11, 5)),
            new(8, "Наушники Apple AirPods Pro 2", 2, 2, 19990m, 30, true, new DateTime(2026, 1, 25)),
            new(9, "Часы Apple Watch SE", 2, 1, 24990m, 5, true, new DateTime(2026, 2, 1)),
            new(10, "Квадрокоптер DJI Mini 4 Pro", 2, 5, 79990m, 7, true, new DateTime(2026, 2, 3)),
            new(11, "Колонка JBL Go 3", 2, 2, 3990m, 22, true, new DateTime(2026, 2, 5)),
            new(12, "Повербанк Xiaomi 20000 mAh", 2, 2, 3990m, 80, true, new DateTime(2026, 2, 6)),
            new(13, "Лента светодиодная Yeelight", 2, null, 2490m, 120, true, new DateTime(2026, 2, 8)),
            new(14, "Экшн-камера GoPro HERO13 Black", 2, 5, 34990m, 0, true, new DateTime(2026, 2, 10)),
            new(15, "Худи Nike Club Fleece", 3, 4, 6990m, 25, true, new DateTime(2026, 2, 12)),
            new(16, "Кроссовки Nike Air Force 1", 3, 4, 12990m, 12, true, new DateTime(2026, 2, 14)),
            new(17, "Кепка New Era 9FORTY", 3, 4, 2990m, 70, true, new DateTime(2026, 2, 15)),
            new(18, "Рюкзак Herschel Little America", 3, 4, 7490m, 18, true, new DateTime(2026, 2, 17)),
            new(19, "Пуховик The North Face Nuptse", 3, 4, 36990m, 2, true, new DateTime(2026, 2, 19)),
            new(20, "Фигурка Funko Pop! Дарт Вейдер", 4, 5, 1990m, 14, true, new DateTime(2026, 2, 20)),
            new(21, "Фигурка Funko Pop! Пикачу", 4, 5, 1990m, 6, true, new DateTime(2026, 2, 21)),
            new(22, "Конструктор LEGO Star Wars «Тысячелетний сокол»", 4, 5, 16990m, 1, true, new DateTime(2026, 2, 23)),
            new(23, "Карточки Pokemon TCG, бустеры", 4, 3, 11990m, 90, true, new DateTime(2026, 2, 25)),
            new(24, "Конструктор LEGO NASA Apollo Saturn V", 4, 5, 9990m, 0, false, new DateTime(2025, 12, 12))
        };
    }

    /// <summary>
    /// Создаёт список заказов.
    /// </summary>
    /// <returns>Список заказов.</returns>
    public static List<Order> CreateOrders()
    {
        return new List<Order>
        {
            new(2001, 1, new DateTime(2026, 3, 5), new List<OrderItem>
            {
                new(8, 1, 19990m),
                new(17, 2, 2990m),
                new(20, 1, 1990m)
            }),
            new(2002, 2, new DateTime(2026, 3, 7), new List<OrderItem>
            {
                new(2, 1, 59990m),
                new(4, 1, 17990m),
                new(5, 2, 6490m)
            }),
            new(2003, 3, new DateTime(2026, 3, 10), new List<OrderItem>
            {
                new(8, 2, 18990m),
                new(15, 1, 6990m),
                new(23, 3, 11990m)
            }),
            new(2004, 4, new DateTime(2026, 3, 12), new List<OrderItem>
            {
                new(1, 1, 149990m),
                new(6, 1, 8990m)
            }),
            new(2005, 1, new DateTime(2026, 3, 15), new List<OrderItem>
            {
                new(10, 1, 79990m),
                new(8, 1, 19990m),
                new(21, 2, 1990m)
            }),
            new(2006, 5, new DateTime(2026, 3, 18), new List<OrderItem>
            {
                new(16, 1, 12990m),
                new(17, 3, 2990m),
                new(18, 1, 7490m)
            }),
            new(2007, 2, new DateTime(2026, 3, 20), new List<OrderItem>
            {
                new(22, 1, 16990m),
                new(11, 2, 3990m),
                new(12, 1, 3990m)
            }),
            new(2008, 6, new DateTime(2026, 3, 22), new List<OrderItem>
            {
                new(9, 1, 24990m),
                new(8, 1, 19990m),
                new(19, 1, 36990m)
            })
        };
    }
}