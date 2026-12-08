using FinanceTracker.Data;
using FinanceTracker.Dtos;
using FinanceTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Controllers;

/// <summary>
/// Категории расходов.
/// </summary>
[Route("api/categories")]
public sealed class CategoriesController : ApiControllerBase
{
    private readonly FinanceDbContext _context;

    public CategoriesController(FinanceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список категорий.
    /// </summary>
    /// <param name="isActive">Фильтр по активности (необязательный).</param>
    /// <response code="200">Список категорий.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll([FromQuery] bool? isActive)
    {
        IQueryable<ExpenseCategory> query = _context.Categories.AsNoTracking();

        if (isActive.HasValue)
        {
            query = query.Where(category => category.IsActive == isActive.Value);
        }

        var categories = await query.OrderBy(category => category.Name).ToListAsync();

        return Ok(categories.Select(category => category.ToDto()));
    }

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <response code="200">Категория.</response>
    /// <response code="404">Категория не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        return category is null ? NotFound() : Ok(category.ToDto());
    }

    /// <summary>
    /// Создаёт категорию.
    /// </summary>
    /// <param name="request">Данные категории.</param>
    /// <response code="201">Категория создана.</response>
    /// <response code="400">Данные некорректны.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryDto>> Create(CategoryRequest request)
    {
        var category = new ExpenseCategory
        {
            Name = request.Name.Trim(),
            MonthlyBudget = request.MonthlyBudget,
            IsActive = request.IsActive
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category.ToDto());
    }

    /// <summary>
    /// Изменяет категорию.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="request">Новые данные категории.</param>
    /// <response code="200">Категория изменена.</response>
    /// <response code="400">Данные некорректны.</response>
    /// <response code="404">Категория не найдена.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> Update(int id, CategoryRequest request)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        category.Name = request.Name.Trim();
        category.MonthlyBudget = request.MonthlyBudget;
        category.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return Ok(category.ToDto());
    }

    /// <summary>
    /// Удаляет категорию. Категорию со статьями удалить нельзя, её можно сделать неактивной.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <response code="204">Категория удалена.</response>
    /// <response code="404">Категория не найдена.</response>
    /// <response code="409">В категории есть статьи расходов.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category is null)
        {
            return NotFound();
        }

        var hasItems = await _context.ExpenseItems.AnyAsync(item => item.CategoryId == id);

        if (hasItems)
        {
            return ConflictProblem("В категории есть статьи расходов. Сделайте её неактивной вместо удаления.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}