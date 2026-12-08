using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Dtos;

/// <summary>
/// Данные для создания и изменения транзакции.
/// </summary>
public sealed class TransactionRequest
{
    /// <summary>
    /// Дата транзакции (без времени), например 2026-12-09.
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Сумма в рублях (положительное число).
    /// </summary>
    [Range(0.01d, 1_000_000d)]
    public decimal Amount { get; set; }

    /// <summary>
    /// Комментарий, например «Купил продукты на неделю».
    /// </summary>
    [StringLength(200)]
    public string? Comment { get; set; }

    /// <summary>
    /// Идентификатор статьи расходов.
    /// </summary>
    public int ExpenseItemId { get; set; }
}

/// <summary>
/// Транзакция.
/// </summary>
public sealed class TransactionDto
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string Comment { get; set; } = string.Empty;

    public int ExpenseItemId { get; set; }

    public string ExpenseItemName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;
}

/// <summary>
/// Цвет стикера дня.
/// </summary>
public enum DaySticker
{
    /// <summary>
    /// Менее 500 рублей: день прошёл экономно.
    /// </summary>
    Green,

    /// <summary>
    /// От 500 до 2000 рублей: траты в пределах обычного.
    /// </summary>
    Yellow,

    /// <summary>
    /// Более 2000 рублей: день был затратным.
    /// </summary>
    Red
}

/// <summary>
/// Итоги дня с цветом стикера.
/// </summary>
public sealed class DaySummaryDto
{
    public DateOnly Date { get; set; }

    public decimal TotalAmount { get; set; }

    public int TransactionsCount { get; set; }

    public DaySticker Sticker { get; set; }
}