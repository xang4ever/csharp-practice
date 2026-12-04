using System.Globalization;
using System.Text;
using Practice.StoreAnalytics.Data;
using Practice.StoreAnalytics.Models;
using Practice.StoreAnalytics.Services;

CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
Console.OutputEncoding = Encoding.UTF8;

var categories = TestDataFactory.CreateCategories();
var suppliers = TestDataFactory.CreateSuppliers();
var products = TestDataFactory.CreateProducts();
var orders = TestDataFactory.CreateOrders();

var report = StoreAnalyticsService.BuildReport(
    categories,
    suppliers,
    products,
    orders,
    minPrice: 1000m,
    maxPrice: 50000m,
    categoryId: null,
    searchText: null,
    pageNumber: 1,
    pageSize: 5);

Console.WriteLine("=== Общие показатели ===");
Console.WriteLine($"Всего товаров: {report.TotalProducts}");
Console.WriteLine($"Активных товаров: {report.ActiveProducts}");
Console.WriteLine($"Нет в наличии: {report.OutOfStockProducts}");
Console.WriteLine($"Стоимость запасов: {report.TotalStockValue:F2} руб.");
Console.WriteLine($"Средняя цена активных товаров: {FormatPrice(report.AverageActiveProductPrice)} руб.");
Console.WriteLine();

Console.WriteLine("=== Каталог, страница 1 ===");
PrintCatalog(report.CatalogPage);
Console.WriteLine();

var secondPage = StoreAnalyticsService.BuildReport(
    categories,
    suppliers,
    products,
    orders,
    minPrice: 1000m,
    maxPrice: 50000m,
    categoryId: null,
    searchText: null,
    pageNumber: 2,
    pageSize: 5);

Console.WriteLine("=== Каталог, страница 2 ===");
PrintCatalog(secondPage.CatalogPage);
Console.WriteLine();

Console.WriteLine("=== Отчёт по категориям ===");

foreach (var category in report.Categories)
{
    Console.WriteLine(
        $"{category.CategoryName}: товаров {category.ProductCount}, активных {category.ActiveProductCount}, "
        + $"в наличии {category.InStockProductCount}, остаток {category.TotalStockQuantity} шт., "
        + $"запасы на {category.TotalStockValue:F2} руб., мин. {FormatPrice(category.MinPrice)}, "
        + $"макс. {FormatPrice(category.MaxPrice)}, средняя {FormatPrice(category.AveragePrice)}");
}

Console.WriteLine();

Console.WriteLine("=== Топ продаж ===");
var rank = 1;

foreach (var sale in report.TopSellingProducts)
{
    Console.WriteLine(
        $"{rank}. {sale.ProductName}: продано {sale.TotalQuantity} шт., "
        + $"заказов {sale.OrdersCount}, выручка {sale.Revenue:F2} руб.");
    rank++;
}

Console.WriteLine();

Console.WriteLine("=== Ценовые диапазоны, где больше одного товара ===");

foreach (var group in StoreAnalyticsService.BuildPriceRangeGroups(categories, products))
{
    if (group.ProductCount > 1)
    {
        Console.WriteLine(
            $"{group.CategoryName}: {group.LowerBound:F0}–{group.UpperBound:F0} руб. — {group.ProductCount} тов.");
    }
}

Console.WriteLine();

Console.WriteLine("=== Отложенное выполнение ===");
LinqDemonstrations.ShowDeferredExecution(products);
Console.WriteLine();

Console.WriteLine("=== IQueryable и IEnumerable ===");
LinqDemonstrations.ShowQueryableAndEnumerable(products);
Console.WriteLine();

Console.WriteLine("=== Проверка входных данных ===");

try
{
    StoreAnalyticsService.BuildReport(categories, suppliers, products, orders, null, null, null, null, 0, 5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Страница 0: {ex.GetType().Name}");
}

try
{
    StoreAnalyticsService.BuildReport(categories, suppliers, products, orders, 500m, 100m, null, null, 1, 5);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Цены 500 и 100: {ex.Message}");
}

var brokenProducts = new List<Product> { products[0] with { Price = -1m } };

try
{
    StoreAnalyticsService.BuildReport(categories, suppliers, brokenProducts, orders, null, null, null, null, 1, 5);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Отрицательная цена: {ex.Message}");
}

static string FormatPrice(decimal? price)
{
    return price.HasValue ? $"{price.Value:F2}" : "нет данных";
}

static void PrintCatalog(IReadOnlyList<ProductCatalogItem> page)
{
    foreach (var item in page)
    {
        Console.WriteLine(
            $"{item.Id}. {item.Name} — {item.CategoryName}, поставщик: {item.SupplierName}, "
            + $"{item.Price:F2} руб. (с НДС {item.PriceWithTax:F2}), {item.StockStatus}");
    }
}