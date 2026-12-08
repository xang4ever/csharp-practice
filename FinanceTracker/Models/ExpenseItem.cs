namespace FinanceTracker.Models;

/// <summary>
/// Статья расходов.
/// </summary>
public sealed class ExpenseItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public ExpenseCategory Category { get; set; } = null!;

    public bool IsActive { get; set; } = true;
}