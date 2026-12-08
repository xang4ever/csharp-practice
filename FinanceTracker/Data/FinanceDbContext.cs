using FinanceTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FinanceTracker.Data;

/// <summary>
/// Контекст базы данных учёта финансов.
/// </summary>
public sealed class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options)
        : base(options)
    {
    }

    public DbSet<ExpenseCategory> Categories => Set<ExpenseCategory>();

    public DbSet<ExpenseItem> ExpenseItems => Set<ExpenseItem>();

    public DbSet<ExpenseTransaction> Transactions => Set<ExpenseTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExpenseCategory>(builder =>
        {
            builder.ToTable("Categories");
            builder.Property(category => category.Name).IsRequired().HasMaxLength(100);
            builder.Property(category => category.MonthlyBudget).HasPrecision(18, 2);
        });

        modelBuilder.Entity<ExpenseItem>(builder =>
        {
            builder.ToTable("ExpenseItems");
            builder.Property(item => item.Name).IsRequired().HasMaxLength(100);

            // Категорию со статьями удалить нельзя.
            builder.HasOne(item => item.Category)
                .WithMany(category => category.Items)
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExpenseTransaction>(builder =>
        {
            builder.ToTable("Transactions");
            builder.Property(transaction => transaction.Date).HasColumnType("date");
            builder.Property(transaction => transaction.Amount).HasPrecision(18, 2);
            builder.Property(transaction => transaction.Comment).HasMaxLength(200);

            // Статью, по которой есть транзакции, удалить нельзя.
            builder.HasOne(transaction => transaction.ExpenseItem)
                .WithMany()
                .HasForeignKey(transaction => transaction.ExpenseItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Индекс ускоряет выборки по дню и месяцу.
            builder.HasIndex(transaction => transaction.Date);
        });

        // Начальные данные, чтобы было с чем работать в Swagger и Postman.
        modelBuilder.Entity<ExpenseCategory>().HasData(
            new ExpenseCategory { Id = 1, Name = "Продукты", MonthlyBudget = 25000m, IsActive = true },
            new ExpenseCategory { Id = 2, Name = "Транспорт", MonthlyBudget = 6000m, IsActive = true },
            new ExpenseCategory { Id = 3, Name = "Развлечения", MonthlyBudget = 8000m, IsActive = true });

        modelBuilder.Entity<ExpenseItem>().HasData(
            new ExpenseItem { Id = 1, Name = "Продукты на неделю", CategoryId = 1, IsActive = true },
            new ExpenseItem { Id = 2, Name = "Обед в столовой", CategoryId = 1, IsActive = true },
            new ExpenseItem { Id = 3, Name = "Проезд на метро", CategoryId = 2, IsActive = true },
            new ExpenseItem { Id = 4, Name = "Кино", CategoryId = 3, IsActive = true },
            new ExpenseItem { Id = 5, Name = "Старая подписка", CategoryId = 3, IsActive = false });
    }
}