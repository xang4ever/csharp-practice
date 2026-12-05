namespace BookingSystem;

/// <summary>
/// Репозиторий мероприятий.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Проверяет, существует ли мероприятие.
    /// </summary>
    bool Exists(int eventId);

    /// <summary>
    /// Возвращает число свободных мест.
    /// </summary>
    int GetAvailableSeats(int eventId);

    /// <summary>
    /// Резервирует места.
    /// </summary>
    void ReserveSeats(int eventId, int seatsCount);

    /// <summary>
    /// Освобождает ранее зарезервированные места.
    /// </summary>
    void ReleaseSeats(int eventId, int seatsCount);
}

/// <summary>
/// Репозиторий бронирований.
/// </summary>
public interface IBookingRepository
{
    /// <summary>
    /// Сохраняет бронирование.
    /// </summary>
    void Save(Booking booking);
}

/// <summary>
/// Платёжный сервис.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Списывает сумму с клиента.
    /// </summary>
    /// <returns>True, если оплата прошла.</returns>
    bool Charge(string customerEmail, decimal amount);
}

/// <summary>
/// Источник текущего времени.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Текущее время в UTC.
    /// </summary>
    DateTimeOffset UtcNow { get; }
}

/// <summary>
/// Генератор идентификаторов бронирований.
/// </summary>
public interface IBookingIdGenerator
{
    /// <summary>
    /// Создаёт новый идентификатор.
    /// </summary>
    Guid Create();
}