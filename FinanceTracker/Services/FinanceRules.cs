using FinanceTracker.Dtos;

namespace FinanceTracker.Services;

/// <summary>
/// Бизнес-правила приложения.
/// </summary>
public static class FinanceRules
{
    /// <summary>
    /// Максимальная суммарная стоимость транзакций за один день (техническое ограничение).
    /// </summary>
    public const decimal MaxDailyTotal = 1_000_000m;

    private const decimal GreenDayLimit = 500m;
    private const decimal YellowDayLimit = 2000m;

    /// <summary>
    /// Определяет цвет стикера по сумме трат за день.
    /// </summary>
    /// <param name="dayTotal">Сумма трат за день.</param>
    /// <returns>Цвет стикера.</returns>
    public static DaySticker GetSticker(decimal dayTotal)
    {
        if (dayTotal < GreenDayLimit)
        {
            return DaySticker.Green;
        }

        if (dayTotal <= YellowDayLimit)
        {
            return DaySticker.Yellow;
        }

        return DaySticker.Red;
    }
}