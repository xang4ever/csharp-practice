using FinanceTracker.Data;
using FinanceTracker.Dtos;
using FinanceTracker.Models;
using FinanceTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Controllers;

/// <summary>
/// Транзакции (факты совершения расходов).
/// </summary>
[Route("api/transactions")]
public sealed class TransactionsController : ApiControllerBase
{
    private readonly FinanceDbContext _context;

    public TransactionsController(FinanceDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список транзакций: за всё время, за день или за месяц.
    /// </summary>
    /// <param name="date">Дата (формат 2026-12-09). Выборка за один день.</param>
    /// <param name="year">Год. Используется вместе с month.</param>
    /// <param name="month">Месяц от 1 до 12. Используется вместе с year.</param>
    /// <response code="200">Список транзакций, новые сверху.</response>
    /// <response code="400">Параметры выборки заданы неверно.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] int? year,
        [FromQuery] int? month)
    {
        if (date.HasValue && (year.HasValue || month.HasValue))
        {
            return BadRequestProblem("Укажите либо date, либо year и month.");
        }

        if (year.HasValue != month.HasValue)
        {
            return BadRequestProblem("Для выборки за месяц нужны оба параметра: year и month.");
        }

        IQueryable<ExpenseTransaction> query = _context.Transactions
            .AsNoTracking()
            .Include(t => t.ExpenseItem)
            .ThenInclude(i => i.Category);

        if (date.HasValue)
        {
            query = query.Where(t => t.Date == date.Value);
        }
        else if (year.HasValue && month.HasValue)
        {
            if (year < 1 || year > 9998 || month < 1 || month > 12)
            {
                return BadRequestProblem("Год должен быть от 1 до 9998, месяц от 1 до 12.");
            }

            var monthStart = new DateOnly(year.Value, month.Value, 1);
            var nextMonthStart = monthStart.AddMonths(1);

            query = query.Where(t => t.Date >= monthStart && t.Date < nextMonthStart);
        }

        var transactions = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return Ok(transactions.Select(t => t.ToDto()));
    }

    /// <summary>
    /// Возвращает итоги дня и цвет стикера: до 500 рублей зелёный, от 500 до 2000 жёлтый, свыше 2000 красный.
    /// </summary>
    /// <param name="date">Дата (формат 2026-12-09). Если не указана, берётся сегодняшний день.</param>
    /// <response code="200">Итоги дня.</response>
    [HttpGet("day-summary")]
    [ProducesResponseType(typeof(DaySummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DaySummaryDto>> GetDaySummary([FromQuery] DateOnly? date)
    {
        var day = date ?? DateOnly.FromDateTime(DateTime.Today);

        var amounts = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.Date == day)
            .Select(t => t.Amount)
            .ToListAsync();

        var total = amounts.Sum();

        return Ok(new DaySummaryDto
        {
            Date = day,
            TotalAmount = total,
            TransactionsCount = amounts.Count,
            Sticker = FinanceRules.GetSticker(total)
        });
    }

    /// <summary>
    /// Возвращает транзакцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <response code="200">Транзакция.</response>
    /// <response code="404">Транзакция не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionDto>> GetById(int id)
    {
        var transaction = await _context.Transactions
            .AsNoTracking()
            .Include(t => t.ExpenseItem)
            .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        return transaction is null ? NotFound() : Ok(transaction.ToDto());
    }

    /// <summary>
    /// Создаёт транзакцию. Неактивную статью выбрать нельзя, за день нельзя потратить больше 1 000 000 рублей.
    /// </summary>
    /// <param name="request">Данные транзакции.</param>
    /// <response code="201">Транзакция создана.</response>
    /// <response code="400">Данные некорректны или нарушено бизнес-правило.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransactionDto>> Create(TransactionRequest request)
    {
        if (request.Date == default)
        {
            return BadRequestProblem("Укажите дату транзакции.");
        }

        var item = await FindItemAsync(request.ExpenseItemId);

        if (item is null)
        {
            return BadRequestProblem("Статья расходов не найдена.");
        }

        if (!item.IsActive)
        {
            return BadRequestProblem("Неактивную статью расходов выбрать нельзя.");
        }

        if (await ExceedsDailyLimitAsync(request.Date, request.Amount, excludedTransactionId: 0))
        {
            return BadRequestProblem(DailyLimitMessage(request.Date));
        }

        var transaction = new ExpenseTransaction
        {
            Date = request.Date,
            Amount = request.Amount,
            Comment = request.Comment?.Trim() ?? string.Empty,
            ExpenseItem = item
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction.ToDto());
    }

    /// <summary>
    /// Изменяет транзакцию. Если статья расходов стала неактивной, сменить её в транзакции нельзя.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="request">Новые данные транзакции.</param>
    /// <response code="200">Транзакция изменена.</response>
    /// <response code="400">Данные некорректны или нарушено бизнес-правило.</response>
    /// <response code="404">Транзакция не найдена.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionDto>> Update(int id, TransactionRequest request)
    {
        if (request.Date == default)
        {
            return BadRequestProblem("Укажите дату транзакции.");
        }

        var transaction = await _context.Transactions
            .Include(t => t.ExpenseItem)
            .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction is null)
        {
            return NotFound();
        }

        if (transaction.ExpenseItemId != request.ExpenseItemId)
        {
            if (!transaction.ExpenseItem.IsActive)
            {
                return BadRequestProblem("Статья расходов стала неактивной, её нельзя менять в этой транзакции.");
            }

            var newItem = await FindItemAsync(request.ExpenseItemId);

            if (newItem is null)
            {
                return BadRequestProblem("Статья расходов не найдена.");
            }

            if (!newItem.IsActive)
            {
                return BadRequestProblem("Неактивную статью расходов выбрать нельзя.");
            }

            transaction.ExpenseItem = newItem;
        }

        if (await ExceedsDailyLimitAsync(request.Date, request.Amount, excludedTransactionId: id))
        {
            return BadRequestProblem(DailyLimitMessage(request.Date));
        }

        transaction.Date = request.Date;
        transaction.Amount = request.Amount;
        transaction.Comment = request.Comment?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync();

        return Ok(transaction.ToDto());
    }

    /// <summary>
    /// Удаляет транзакцию.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <response code="204">Транзакция удалена.</response>
    /// <response code="404">Транзакция не найдена.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction is null)
        {
            return NotFound();
        }

        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private Task<ExpenseItem?> FindItemAsync(int itemId)
    {
        return _context.ExpenseItems
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Id == itemId);
    }

    // Проверяет, не превысит ли новая сумма дневной лимит. При изменении транзакции её саму не считаем.
    private async Task<bool> ExceedsDailyLimitAsync(DateOnly date, decimal amount, int excludedTransactionId)
    {
        var otherTotal = await _context.Transactions
            .Where(t => t.Date == date && t.Id != excludedTransactionId)
            .SumAsync(t => t.Amount);

        return otherTotal + amount > FinanceRules.MaxDailyTotal;
    }

    private static string DailyLimitMessage(DateOnly date)
    {
        return $"Сумма трат за {date:yyyy-MM-dd} не может превышать {FinanceRules.MaxDailyTotal:0} руб.";
    }
}