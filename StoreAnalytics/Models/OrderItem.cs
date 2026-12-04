namespace Practice.StoreAnalytics.Models;

/// <summary>
/// Строка заказа.
/// </summary>
public sealed record OrderItem(
    int ProductId,
    int Quantity,
    decimal UnitPrice);