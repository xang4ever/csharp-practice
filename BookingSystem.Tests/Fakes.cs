namespace BookingSystem.Tests;

/// <summary>
/// Тестовая реализация репозитория мероприятий.
/// </summary>
public sealed class FakeEventRepository : IEventRepository
{
    /// <summary>
    /// Журнал вызовов в порядке их выполнения.
    /// </summary>
    public List<string> Calls { get; } = new();

    /// <summary>
    /// Существует ли мероприятие.
    /// </summary>
    public bool EventExists { get; set; } = true;

    /// <summary>
    /// Количество свободных мест.
    /// </summary>
    public int AvailableSeats { get; set; }

    /// <summary>
    /// Число вызовов ReserveSeats.
    /// </summary>
    public int ReserveCallsCount => Calls.Count(call => call == nameof(ReserveSeats));

    /// <summary>
    /// Число вызовов ReleaseSeats.
    /// </summary>
    public int ReleaseCallsCount => Calls.Count(call => call == nameof(ReleaseSeats));

    /// <summary>
    /// Количество мест в последнем вызове ReserveSeats.
    /// </summary>
    public int LastReservedSeats { get; private set; }

    /// <summary>
    /// Количество мест в последнем вызове ReleaseSeats.
    /// </summary>
    public int LastReleasedSeats { get; private set; }

    /// <inheritdoc />
    public bool Exists(int eventId)
    {
        Calls.Add(nameof(Exists));

        return EventExists;
    }

    /// <inheritdoc />
    public int GetAvailableSeats(int eventId)
    {
        Calls.Add(nameof(GetAvailableSeats));

        return AvailableSeats;
    }

    /// <inheritdoc />
    public void ReserveSeats(int eventId, int seatsCount)
    {
        Calls.Add(nameof(ReserveSeats));
        LastReservedSeats = seatsCount;
    }

    /// <inheritdoc />
    public void ReleaseSeats(int eventId, int seatsCount)
    {
        Calls.Add(nameof(ReleaseSeats));
        LastReleasedSeats = seatsCount;
    }
}

/// <summary>
/// Тестовая реализация репозитория бронирований.
/// </summary>
public sealed class FakeBookingRepository : IBookingRepository
{
    /// <summary>
    /// Сохранённые бронирования.
    /// </summary>
    public List<Booking> SavedBookings { get; } = new();

    /// <inheritdoc />
    public void Save(Booking booking)
    {
        SavedBookings.Add(booking);
    }
}

/// <summary>
/// Тестовая реализация платёжного сервиса.
/// </summary>
public sealed class FakePaymentService : IPaymentService
{
    /// <summary>
    /// Результат оплаты.
    /// </summary>
    public bool ChargeResult { get; set; } = true;

    /// <summary>
    /// Исключение, которое нужно выбросить при оплате.
    /// </summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>
    /// Число вызовов Charge.
    /// </summary>
    public int ChargeCallsCount { get; private set; }

    /// <summary>
    /// Сумма последнего вызова Charge.
    /// </summary>
    public decimal LastChargedAmount { get; private set; }

    /// <inheritdoc />
    public bool Charge(string customerEmail, decimal amount)
    {
        ChargeCallsCount++;
        LastChargedAmount = amount;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return ChargeResult;
    }
}

/// <summary>
/// Тестовая реализация часов.
/// </summary>
public sealed class FakeClock : IClock
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow { get; set; }
}

/// <summary>
/// Тестовая реализация генератора идентификаторов.
/// </summary>
public sealed class FakeBookingIdGenerator : IBookingIdGenerator
{
    /// <summary>
    /// Идентификатор, который вернёт генератор.
    /// </summary>
    public Guid NextId { get; set; }

    /// <summary>
    /// Число вызовов Create.
    /// </summary>
    public int CreateCallsCount { get; private set; }

    /// <inheritdoc />
    public Guid Create()
    {
        CreateCallsCount++;

        return NextId;
    }
}