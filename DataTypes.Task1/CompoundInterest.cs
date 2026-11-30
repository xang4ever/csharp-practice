using System.Globalization;

namespace Practice.DataTypes;

/// <summary>
/// Расчёт сложных процентов.
/// </summary>
public static class CompoundInterest
{
    /// <summary>
    /// Формирует строку с расчётом сложных процентов по годам.
    /// </summary>
    /// <param name="initialDeposit">Начальный вклад.</param>
    /// <param name="years">Количество лет.</param>
    /// <param name="interestRate">Годовая процентная ставка в процентах.</param>
    /// <returns>Строка с суммой накоплений за каждый год.</returns>
    public static string BuildReport(decimal initialDeposit, int years, decimal interestRate)
    {
        var lines = new List<string>();
        var balance = initialDeposit;
        var multiplier = 1 + (interestRate / 100);

        for (var year = 1; year <= years; year++)
        {
            balance *= multiplier;

            var formattedBalance = balance.ToString("F2", CultureInfo.InvariantCulture);
            lines.Add($"Год {year}: {formattedBalance} руб.");
        }

        return string.Join(Environment.NewLine, lines);
    }
}