using FinanceTracker.Models;

namespace FinanceTracker.Dtos;

/// <summary>
/// Преобразование сущностей в DTO.
/// </summary>
public static class MappingExtensions
{
    public static CategoryDto ToDto(this ExpenseCategory category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            MonthlyBudget = category.MonthlyBudget,
            IsActive = category.IsActive
        };
    }

    public static ExpenseItemDto ToDto(this ExpenseItem item)
    {
        return new ExpenseItemDto
        {
            Id = item.Id,
            Name = item.Name,
            CategoryId = item.CategoryId,
            CategoryName = item.Category.Name,
            IsActive = item.IsActive
        };
    }

    public static TransactionDto ToDto(this ExpenseTransaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Date = transaction.Date,
            Amount = transaction.Amount,
            Comment = transaction.Comment,
            ExpenseItemId = transaction.ExpenseItemId,
            ExpenseItemName = transaction.ExpenseItem.Name,
            CategoryName = transaction.ExpenseItem.Category.Name
        };
    }
}