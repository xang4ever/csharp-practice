using Practice.StoreAnalytics.Models;

namespace Practice.StoreAnalytics.Services;

/// <summary>
/// Формирование аналитических отчётов магазина.
/// </summary>
public static class StoreAnalyticsService
{
    private const string UnknownCategoryName = "Неизвестная категория";
    private const string UnknownSupplierName = "Не указан";
    private const decimal TaxMultiplier = 1.2m;
    private const decimal PriceRangeStep = 500m;
    private const int LowStockThreshold = 5;
    private const int TopSellingCount = 5;

    /// <summary>
    /// Строит итоговый отчёт аналитики магазина.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="suppliers">Поставщики.</param>
    /// <param name="products">Товары.</param>
    /// <param name="orders">Заказы.</param>
    /// <param name="minPrice">Минимальная цена в каталоге.</param>
    /// <param name="maxPrice">Максимальная цена в каталоге.</param>
    /// <param name="categoryId">Идентификатор категории для фильтра.</param>
    /// <param name="searchText">Текст для поиска по названию.</param>
    /// <param name="pageNumber">Номер страницы каталога (с единицы).</param>
    /// <param name="pageSize">Размер страницы каталога.</param>
    /// <returns>Отчёт аналитики.</returns>
    public static StoreAnalyticsReport BuildReport(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(orders);

        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        if (minPrice > maxPrice)
        {
            throw new ArgumentException("Минимальная цена не может быть больше максимальной.");
        }

        // Входные последовательности читаются несколько раз, поэтому один раз фиксируем их в списках.
        var categoryList = categories.ToList();
        var supplierList = suppliers.ToList();
        var productList = products.ToList();
        var orderList = orders.ToList();

        ValidateProducts(productList);
        ValidateOrders(orderList);

        if (categoryId.HasValue)
        {
            // Single: категория с таким идентификатором должна быть ровно одна.
            // Если её нет или их несколько, будет InvalidOperationException.
            _ = categoryList.Single(category => category.Id == categoryId.Value);
        }

        // Каталог товаров. Запрос строится по частям и пока не выполняется (отложенное выполнение).
        IEnumerable<Product> filteredProducts = productList;

        filteredProducts = filteredProducts.Where(product => product.IsActive);

        if (minPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var search = searchText.Trim();
            filteredProducts = filteredProducts.Where(product =>
                product.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        filteredProducts = filteredProducts.Where(product => product.StockQuantity > 0);

        // Query syntax с левыми соединениями: товар остаётся в выдаче, даже если
        // у него нет категории или поставщика (DefaultIfEmpty даёт null).
        var catalogQuery =
            from product in filteredProducts
            join category in categoryList
                on product.CategoryId equals category.Id
                into categoryGroup
            from category in categoryGroup.DefaultIfEmpty()
            join supplier in supplierList
                on product.SupplierId equals (int?)supplier.Id
                into supplierGroup
            from supplier in supplierGroup.DefaultIfEmpty()
            select new ProductCatalogItem(
                product.Id,
                product.Name,
                category?.Name ?? UnknownCategoryName,
                supplier?.Name ?? UnknownSupplierName,
                product.Price,
                CalculatePriceWithTax(product.Price),
                GetStockStatus(product.StockQuantity),
                product.IsActive);

        // Смещение считаем в long, чтобы большой номер страницы не вызвал переполнение int.
        var offset = (long)(pageNumber - 1) * pageSize;
        var skipCount = (int)Math.Min(offset, int.MaxValue);

        // OrderBy обязателен перед Skip и Take: без сортировки порядок элементов не определён,
        // и страницы могут пересекаться или терять товары.
        // ThenBy по Name и Id нужен при одинаковых ценах: Id уникален, поэтому порядок
        // всегда один и тот же, и товар не «прыгает» между страницами.
        // ToList() только в конце: фильтры, сортировка и страница описываются одним запросом,
        // и в память попадает лишь одна страница. Ранний ToList() создал бы лишние копии
        // всего набора до фильтрации.
        var catalogPage = catalogQuery
            .OrderBy(item => item.Price)
            .ThenBy(item => item.Name)
            .ThenBy(item => item.Id)
            .Skip(skipCount)
            .Take(pageSize)
            .ToList();

        // Общие показатели.
        var totalProducts = productList.Count;
        var activeProducts = productList.Count(product => product.IsActive);

        // Any останавливается на первом найденном товаре. В тестовых данных результат true.
        // Если нулевых остатков нет, лишний подсчёт не нужен.
        var hasOutOfStock = productList.Any(product => product.StockQuantity == 0);
        var outOfStockProducts = hasOutOfStock
            ? productList.Count(product => product.StockQuantity == 0)
            : 0;

        // FirstOrDefault: первый товар дороже 50 000. В тестовых данных это «Ноутбук Вега»
        // (89 900). Если такого товара нет, будет null, а не исключение.
        var firstExpensiveProduct = productList.FirstOrDefault(product => product.Price > 50_000m);

        var totalStockValue = productList.Sum(product => product.Price * product.StockQuantity);

        // Если активных товаров нет, Average по decimal? вернёт null, а не исключение.
        var averageActiveProductPrice = productList
            .Where(product => product.IsActive)
            .Select(product => (decimal?)product.Price)
            .Average();

        var categoryReports = BuildCategoryReports(categoryList, productList);
        var topSellingProducts = BuildTopSellingProducts(orderList, productList);

        return new StoreAnalyticsReport(
            totalProducts,
            activeProducts,
            outOfStockProducts,
            totalStockValue,
            averageActiveProductPrice,
            catalogPage,
            categoryReports,
            topSellingProducts);
    }

    /// <summary>
    /// Группирует товары по категории и ценовому диапазону.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="products">Товары.</param>
    /// <returns>Группы товаров по диапазонам цен.</returns>
    public static IReadOnlyList<PriceRangeGroupReport> BuildPriceRangeGroups(
        IEnumerable<Category> categories,
        IEnumerable<Product> products)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(products);

        var categoryNames = categories.ToDictionary(category => category.Id, category => category.Name);

        // Составной ключ: категория и нижняя граница диапазона.
        // Деление на 500m и decimal.Floor дают точную границу без потери дробной части.
        return products
            .GroupBy(product => new
            {
                product.CategoryId,
                LowerBound = decimal.Floor(product.Price / PriceRangeStep) * PriceRangeStep
            })
            .Select(group => new PriceRangeGroupReport(
                categoryNames.GetValueOrDefault(group.Key.CategoryId, UnknownCategoryName),
                group.Key.LowerBound,
                group.Key.LowerBound + PriceRangeStep,
                group.Count()))
            .OrderBy(report => report.CategoryName)
            .ThenBy(report => report.LowerBound)
            .ToList();
    }

    private static void ValidateProducts(List<Product> productList)
    {
        // All: проверяем, что цены и остатки неотрицательны. В тестовых данных результат true.
        var allValid = productList.All(product => (product.Price >= 0) && (product.StockQuantity >= 0));

        if (allValid)
        {
            return;
        }

        var invalidProduct = productList.First(product => (product.Price < 0) || (product.StockQuantity < 0));
        throw new ArgumentException($"Товар №{invalidProduct.Id} имеет отрицательную цену или остаток.");
    }

    private static void ValidateOrders(List<Order> orderList)
    {
        var invalidItem = orderList
            .SelectMany(order => order.Items)
            .FirstOrDefault(item => (item.Quantity <= 0) || (item.UnitPrice < 0));

        if (invalidItem is not null)
        {
            throw new ArgumentException(
                $"Строка заказа с товаром №{invalidItem.ProductId} содержит недопустимое количество или цену.");
        }
    }

    private static decimal CalculatePriceWithTax(decimal price)
    {
        return decimal.Round(price * TaxMultiplier, 2, MidpointRounding.AwayFromZero);
    }

    private static string GetStockStatus(int stockQuantity)
    {
        return stockQuantity switch
        {
            <= 0 => "Нет в наличии",
            <= LowStockThreshold => "Мало осталось",
            _ => "В наличии"
        };
    }

    private static List<CategoryStockReport> BuildCategoryReports(
        List<Category> categoryList,
        List<Product> productList)
    {
        // GroupJoin сохраняет все категории, в том числе без товаров.
        return categoryList
            .GroupJoin(
                productList,
                category => category.Id,
                product => product.CategoryId,
                (category, categoryProducts) => BuildCategoryReport(category, categoryProducts))
            .OrderBy(report => report.CategoryName)
            .ToList();
    }

    private static CategoryStockReport BuildCategoryReport(
        Category category,
        IEnumerable<Product> categoryProducts)
    {
        // Товары группы перебираются несколько раз, поэтому фиксируем их в списке.
        var products = categoryProducts.ToList();

        // Проекция в decimal? нужна, чтобы для пустой категории Average, Min и Max
        // вернули null вместо исключения.
        var prices = products.Select(product => (decimal?)product.Price);

        return new CategoryStockReport(
            category.Name,
            products.Count,
            products.Count(product => product.IsActive),
            products.Count(product => product.StockQuantity > 0),
            products.Sum(product => product.StockQuantity),
            products.Sum(product => product.Price * product.StockQuantity),
            prices.Average(),
            prices.Min(),
            prices.Max());
    }

    private static List<ProductSalesReport> BuildTopSellingProducts(
        List<Order> orderList,
        List<Product> productList)
    {
        // SelectMany, а не Select: Select вернул бы последовательность списков строк по заказам,
        // а SelectMany разворачивает их в одну плоскую последовательность строк.
        var salesLines = orderList.SelectMany(
            order => order.Items,
            (order, item) => new
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                item.ProductId,
                item.Quantity,
                item.UnitPrice,
                LineTotal = item.Quantity * item.UnitPrice
            });

        // Внутренний Join оставляет только проданные товары, поэтому товар, которого нет
        // ни в одном заказе, в рейтинг не попадает.
        // Distinct нужен для OrdersCount: один товар может быть в заказе несколькими строками,
        // и без Distinct один заказ посчитался бы несколько раз.
        return salesLines
            .Join(
                productList,
                line => line.ProductId,
                product => product.Id,
                (line, product) => new { Line = line, Product = product })
            .GroupBy(pair => new { pair.Product.Id, pair.Product.Name })
            .Select(group => new ProductSalesReport(
                group.Key.Id,
                group.Key.Name,
                group.Sum(pair => pair.Line.Quantity),
                group.Select(pair => pair.Line.OrderId).Distinct().Count(),
                group.Sum(pair => pair.Line.LineTotal)))
            .OrderByDescending(report => report.Revenue)
            .ThenByDescending(report => report.TotalQuantity)
            .ThenBy(report => report.ProductName)
            .ThenBy(report => report.ProductId)
            .Take(TopSellingCount)
            .ToList();
    }
}