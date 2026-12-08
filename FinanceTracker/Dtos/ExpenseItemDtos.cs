using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Dtos;

/// <summary>
/// Данные для создания и изменения статьи расходов.
/// </summary>
public sealed class ExpenseItemRequest
{
    /// <summary>
    /// Название статьи, например «Обед в столовой».
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор категории.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Используется ли статья в текущий момент.
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Статья расходов.
/// </summary>
public sealed class ExpenseItemDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}