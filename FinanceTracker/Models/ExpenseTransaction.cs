namespace FinanceTracker.Models;

/// <summary>
/// Транзакция (факт совершения расхода).
/// </summary>
public sealed class ExpenseTransaction
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string Comment { get; set; } = string.Empty;

    public int ExpenseItemId { get; set; }

    public ExpenseItem ExpenseItem { get; set; } = null!;
}