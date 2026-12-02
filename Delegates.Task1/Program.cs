using System.Globalization;
using System.Text;
using Practice.Delegates;

CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
Console.OutputEncoding = Encoding.UTF8;

var items = new List<OrderItem>
{
    new("Наушники HyperX Cloud III", 6999m, 1),
    new("Телефон iPhone 17 Pro Max", 139499m, 1),
    new("Видеокарта MSI GeForce RTX 5070 VENTUS 3X OC", 149999m, 2),
    new("Портативный аккумулятор Samsung EB-P4520", 4999m, 5)
};

// Мультикаст-делегат: журнал пишется и в консоль, и в список.
var journal = new List<string>();
Action<string> log = message => Console.WriteLine($"[LOG] {message}");
log += journal.Add;

// Лямбды захватывают переменные minPrice и discountPercent (замыкание).
var minPrice = 5000m;
var discountPercent = 10m;

Predicate<OrderItem> shouldProcess = item => item.Price >= minPrice;
Func<decimal, decimal> transformPrice = price => Math.Round(price * (1 - (discountPercent / 100)), 2);

// Статическая лямбда не использует внешние переменные.
ItemTotalCalculator calculateItemTotal = static (item, unitPrice) => unitPrice * item.Quantity;

var processor = new OrderProcessor();

EventHandler<OrderProcessedEventArgs> printSummary = (_, args) =>
    Console.WriteLine($"Заказ {args.OrderId} обработан: позиций {args.ProcessedItemsCount}, сумма {args.Total:F2} руб.");

EventHandler<OrderProcessedEventArgs> failingHandler = (_, _) =>
    throw new InvalidOperationException("Сбой в обработчике уведомлений.");

EventHandler<OrderProcessedEventArgs> thirdHandler = (_, _) =>
    Console.WriteLine("Третий подписчик получил уведомление.");

processor.OrderProcessed += printSummary;
processor.OrderProcessed += failingHandler;
processor.OrderProcessed += thirdHandler;

Console.WriteLine("=== Заказ 101 ===");
var firstTotal = processor.Process(101, items, shouldProcess, transformPrice, calculateItemTotal, log);
Console.WriteLine($"Итог заказа 101: {firstTotal:F2} руб.");
Console.WriteLine();

// Меняем захваченные переменные и отписываем сбойный обработчик.
minPrice = 1000m;
discountPercent = 20m;
processor.OrderProcessed -= failingHandler;

Console.WriteLine("=== Заказ 102 (новые условия, сбойный обработчик отписан) ===");
var secondTotal = processor.Process(102, items, shouldProcess, transformPrice, calculateItemTotal, log);
Console.WriteLine($"Итог заказа 102: {secondTotal:F2} руб.");
Console.WriteLine();

Console.WriteLine("=== Проверка входных данных ===");
var badItems = new List<OrderItem> { new("Брак", -10m, 1) };

try
{
    processor.Process(103, badItems, shouldProcess, transformPrice, calculateItemTotal, log);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Заказ 103 отклонён: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine($"Записей в журнале: {journal.Count}.");