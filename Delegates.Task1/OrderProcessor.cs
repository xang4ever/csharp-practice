namespace Practice.Delegates;

/// <summary>
/// Обработчик заказов интернет-магазина.
/// </summary>
public sealed class OrderProcessor
{
    /// <summary>
    /// Возникает после успешной обработки заказа.
    /// </summary>
    public event EventHandler<OrderProcessedEventArgs>? OrderProcessed;

    /// <summary>
    /// Обрабатывает заказ и возвращает его итоговую стоимость.
    /// </summary>
    /// <param name="orderId">Номер заказа (положительный).</param>
    /// <param name="items">Позиции заказа.</param>
    /// <param name="shouldProcess">Определяет, включать ли позицию в расчёт.</param>
    /// <param name="transformPrice">Преобразует цену за единицу.</param>
    /// <param name="calculateItemTotal">Считает стоимость позиции.</param>
    /// <param name="log">Журнал обработки (необязательный).</param>
    /// <returns>Итоговая стоимость заказа.</returns>
    /// <exception cref="ArgumentException">Если входные данные недопустимы.</exception>
    public decimal Process(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(shouldProcess);
        ArgumentNullException.ThrowIfNull(transformPrice);
        ArgumentNullException.ThrowIfNull(calculateItemTotal);

        if (orderId <= 0)
        {
            throw new ArgumentException("Номер заказа должен быть положительным.");
        }

        var orderItems = items.ToList();
        ValidateItems(orderItems);

        log?.Invoke($"Начата обработка заказа {orderId}.");

        var total = 0m;
        var processedItemsCount = 0;

        foreach (var item in orderItems)
        {
            if (!shouldProcess(item))
            {
                log?.Invoke($"Товар «{item.Name}» исключён из расчёта.");
                continue;
            }

            var transformedPrice = transformPrice(item.Price);
            log?.Invoke($"Цена товара «{item.Name}» преобразована: {item.Price:F2} → {transformedPrice:F2}.");

            var itemTotal = calculateItemTotal(item, transformedPrice);
            log?.Invoke($"Стоимость позиции «{item.Name}»: {itemTotal:F2} ({item.Quantity} шт.).");

            total += itemTotal;
            processedItemsCount++;
        }

        log?.Invoke($"Обработка заказа {orderId} завершена. Итого: {total:F2}.");

        var args = new OrderProcessedEventArgs(orderId, total, processedItemsCount, DateTimeOffset.Now);
        OnOrderProcessed(args, log);

        return total;
    }

    private static void ValidateItems(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            if (item is null)
            {
                throw new ArgumentException("В заказе есть пустая позиция.");
            }

            if (item.Price < 0)
            {
                throw new ArgumentException($"Цена товара «{item.Name}» не может быть отрицательной.");
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException($"Количество товара «{item.Name}» должно быть положительным.");
            }
        }
    }

    private void OnOrderProcessed(OrderProcessedEventArgs e, Action<string>? log)
    {
        var handlers = OrderProcessed;

        if (handlers is null)
        {
            return;
        }

        // Каждый подписчик вызывается отдельно, чтобы сбой одного не мешал остальным.
        foreach (EventHandler<OrderProcessedEventArgs> handler in handlers.GetInvocationList())
        {
            try
            {
                handler(this, e);
            }
            catch (Exception exception) when (exception is not OutOfMemoryException)
            {
                log?.Invoke($"Ошибка в обработчике события: {exception.Message}");
            }
        }
    }
}