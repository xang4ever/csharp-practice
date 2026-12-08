namespace FinanceTracker.Models;

/// <summary>
/// Категория расходов.
/// </summary>
public sealed class ExpenseCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal MonthlyBudget { get; set; }

    public bool IsActive { get; set; } = true;

    public List<ExpenseItem> Items { get; set; } = new();
}