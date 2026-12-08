using System.ComponentModel.DataAnnotations;

namespace FinanceTracker.Dtos;

/// <summary>
/// Данные для создания и изменения категории.
/// </summary>
public sealed class CategoryRequest
{
    /// <summary>
    /// Название категории, например «Кафе и рестораны».
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Месячный бюджет в рублях.
    /// </summary>
    [Range(0d, 1_000_000_000d)]
    public decimal MonthlyBudget { get; set; }

    /// <summary>
    /// Учитывается ли категория в текущем бюджетировании.
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Категория расходов.
/// </summary>
public sealed class CategoryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal MonthlyBudget { get; set; }

    public bool IsActive { get; set; }
}