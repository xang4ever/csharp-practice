namespace BookingSystem;

/// <summary>
/// Сервис бронирования мест на мероприятия.
/// </summary>
public sealed class BookingService
{
    private const int MinSeatsCount = 1;
    private const int MaxSeatsCount = 10;

    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IPaymentService _paymentService;
    private readonly IClock _clock;
    private readonly IBookingIdGenerator _idGenerator;

    /// <summary>
    /// Создаёт сервис бронирования.
    /// </summary>
    /// <param name="eventRepository">Репозиторий мероприятий.</param>
    /// <param name="bookingRepository">Репозиторий бронирований.</param>
    /// <param name="paymentService">Платёжный сервис.</param>
    /// <param name="clock">Источник времени.</param>
    /// <param name="idGenerator">Генератор идентификаторов.</param>
    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        ArgumentNullException.ThrowIfNull(eventRepository);
        ArgumentNullException.ThrowIfNull(bookingRepository);
        ArgumentNullException.ThrowIfNull(paymentService);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(idGenerator);

        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>
    /// Создаёт бронирование.
    /// </summary>
    /// <param name="request">Запрос на бронирование.</param>
    /// <returns>Созданное бронирование.</returns>
    /// <exception cref="ArgumentException">Если данные запроса недопустимы.</exception>
    /// <exception cref="InvalidOperationException">
    /// Если мероприятия нет или не хватает свободных мест.
    /// </exception>
    public Booking CreateBooking(BookingRequest request)
    {
        ValidateRequest(request);

        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException($"Мероприятие {request.EventId} не найдено.");
        }

        var availableSeats = _eventRepository.GetAvailableSeats(request.EventId);

        if (availableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException(
                $"Недостаточно мест: доступно {availableSeats}, запрошено {request.SeatsCount}.");
        }

        var totalAmount = request.SeatsCount * request.PricePerSeat;
        var bookingId = _idGenerator.Create();
        var createdAt = _clock.UtcNow;

        _eventRepository.ReserveSeats(request.EventId, request.SeatsCount);

        bool isPaid;

        try
        {
            isPaid = _paymentService.Charge(request.CustomerEmail, totalAmount);
        }
        catch (Exception)
        {
            // Освобождаем места и пробрасываем исходное исключение без изменений.
            _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
            throw;
        }

        if (!isPaid)
        {
            _eventRepository.ReleaseSeats(request.EventId, request.SeatsCount);
        }

        var status = isPaid ? BookingStatus.Confirmed : BookingStatus.PaymentFailed;

        var booking = new Booking(
            bookingId,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            status);

        _bookingRepository.Save(booking);

        return booking;
    }

    private static void ValidateRequest(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.EventId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.EventId),
                request.EventId,
                "Идентификатор мероприятия должен быть положительным.");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail) || !request.CustomerEmail.Contains('@'))
        {
            throw new ArgumentException("Email клиента пустой или не содержит символ @.");
        }

        if ((request.SeatsCount < MinSeatsCount) || (request.SeatsCount > MaxSeatsCount))
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.SeatsCount),
                request.SeatsCount,
                $"Количество мест должно быть от {MinSeatsCount} до {MaxSeatsCount}.");
        }

        if (request.PricePerSeat <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.PricePerSeat),
                request.PricePerSeat,
                "Цена за место должна быть положительной.");
        }
    }
}