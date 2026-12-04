namespace Practice.StoreAnalytics.Models;

/// <summary>
/// Товар в выдаче каталога.
/// </summary>
public sealed record ProductCatalogItem(
    int Id,
    string Name,
    string CategoryName,
    string SupplierName,
    decimal Price,
    decimal PriceWithTax,
    string StockStatus,
    bool IsActive);

/// <summary>
/// Итоговый отчёт аналитики магазина.
/// </summary>
public sealed record StoreAnalyticsReport(
    int TotalProducts,
    int ActiveProducts,
    int OutOfStockProducts,
    decimal TotalStockValue,
    decimal? AverageActiveProductPrice,
    IReadOnlyList<ProductCatalogItem> CatalogPage,
    IReadOnlyList<CategoryStockReport> Categories,
    IReadOnlyList<ProductSalesReport> TopSellingProducts);

/// <summary>
/// Отчёт по остаткам в категории.
/// </summary>
public sealed record CategoryStockReport(
    string CategoryName,
    int ProductCount,
    int ActiveProductCount,
    int InStockProductCount,
    int TotalStockQuantity,
    decimal TotalStockValue,
    decimal? AveragePrice,
    decimal? MinPrice,
    decimal? MaxPrice);

/// <summary>
/// Отчёт по продажам товара.
/// </summary>
public sealed record ProductSalesReport(
    int ProductId,
    string ProductName,
    int TotalQuantity,
    int OrdersCount,
    decimal Revenue);

/// <summary>
/// Группа товаров категории в ценовом диапазоне.
/// </summary>
public sealed record PriceRangeGroupReport(
    string CategoryName,
    decimal LowerBound,
    decimal UpperBound,
    int ProductCount);