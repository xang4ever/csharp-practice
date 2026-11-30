namespace Practice.DataTypes;

/// <summary>
/// Вывод ромба из символов x.
/// </summary>
public static class Diamond
{
    /// <summary>
    /// Выводит на экран ромб из символов x, пустой внутри.
    /// </summary>
    /// <param name="diagonalLength">Длина диагонали (положительное нечётное число).</param>
    public static void Print(int diagonalLength)
    {
        var halfLength = diagonalLength / 2;

        for (var row = 0; row < diagonalLength; row++)
        {
            var offset = Math.Abs(halfLength - row);
            var width = diagonalLength - (2 * offset);
            var indent = new string(' ', offset);

            if (width == 1)
            {
                Console.WriteLine($"{indent}x");
            }
            else
            {
                var gap = new string(' ', width - 2);
                Console.WriteLine($"{indent}x{gap}x");
            }
        }
    }
}