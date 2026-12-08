using FinanceTracker.Data;
using FinanceTracker.Dtos;
using FinanceTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Controllers;

/// <summary>
/// Статьи расходов.
/// </summary>
[Route("api/expense-items")]
public sealed class ExpenseItemsController : ApiControllerBase
{
    private readonly FinanceDbContext _context;

    public ExpenseItemsController(FinanceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список статей расходов.
    /// </summary>
    /// <param name="categoryId">Фильтр по категории (необязательный).</param>
    /// <param name="isActive">Фильтр по активности (необязательный).</param>
    /// <response code="200">Список статей.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ExpenseItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ExpenseItemDto>>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] bool? isActive)
    {
        IQueryable<ExpenseItem> query = _context.ExpenseItems
            .AsNoTracking()
            .Include(item => item.Category);

        if (categoryId.HasValue)
        {
            query = query.Where(item => item.CategoryId == categoryId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(item => item.IsActive == isActive.Value);
        }

        var items = await query.OrderBy(item => item.Name).ToListAsync();

        return Ok(items.Select(item => item.ToDto()));
    }

    /// <summary>
    /// Возвращает статью расходов по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <response code="200">Статья расходов.</response>
    /// <response code="404">Статья не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExpenseItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExpenseItemDto>> GetById(int id)
    {
        var item = await _context.ExpenseItems
            .AsNoTracking()
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == id);

        return item is null ? NotFound() : Ok(item.ToDto());
    }

    /// <summary>
    /// Создаёт статью расходов.
    /// </summary>
    /// <param name="request">Данные статьи.</param>
    /// <response code="201">Статья создана.</response>
    /// <response code="400">Данные некорректны или категория не найдена.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ExpenseItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExpenseItemDto>> Create(ExpenseItemRequest request)
    {
        var category = await _context.Categories.FindAsync(request.CategoryId);

        if (category is null)
        {
            return BadRequestProblem("Категория не найдена.");
        }

        var item = new ExpenseItem
        {
            Name = request.Name.Trim(),
            Category = category,
            IsActive = request.IsActive
        };

        _context.ExpenseItems.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
    }

    /// <summary>
    /// Изменяет статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="request">Новые данные статьи.</param>
    /// <response code="200">Статья изменена.</response>
    /// <response code="400">Данные некорректны или категория не найдена.</response>
    /// <response code="404">Статья не найдена.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ExpenseItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExpenseItemDto>> Update(int id, ExpenseItemRequest request)
    {
        var item = await _context.ExpenseItems
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
        {
            return NotFound();
        }

        if (item.CategoryId != request.CategoryId)
        {
            var category = await _context.Categories.FindAsync(request.CategoryId);

            if (category is null)
            {
                return BadRequestProblem("Категория не найдена.");
            }

            item.Category = category;
        }

        item.Name = request.Name.Trim();
        item.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return Ok(item.ToDto());
    }

    /// <summary>
    /// Удаляет статью расходов. Статью с транзакциями удалить нельзя, её можно сделать неактивной.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <response code="204">Статья удалена.</response>
    /// <response code="404">Статья не найдена.</response>
    /// <response code="409">По статье есть транзакции.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.ExpenseItems.FindAsync(id);

        if (item is null)
        {
            return NotFound();
        }

        var hasTransactions = await _context.Transactions.AnyAsync(t => t.ExpenseItemId == id);

        if (hasTransactions)
        {
            return ConflictProblem("По статье есть транзакции. Сделайте её неактивной вместо удаления.");
        }

        _context.ExpenseItems.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}