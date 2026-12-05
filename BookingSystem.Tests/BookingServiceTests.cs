using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookingSystem.Tests;

[TestClass]
public class BookingServiceTests
{
    private const int EventId = 7;
    private const string CustomerEmail = "kazakov@gmail.com";

    private static readonly Guid s_bookingId = new("0f8fad5b-d9cb-469f-a165-70867728950e");
    private static readonly DateTimeOffset s_now = new(2026, 12, 5, 10, 30, 0, TimeSpan.Zero);

    private FakeEventRepository _eventRepository = null!;
    private FakeBookingRepository _bookingRepository = null!;
    private FakePaymentService _paymentService = null!;
    private FakeClock _clock = null!;
    private FakeBookingIdGenerator _idGenerator = null!;
    private BookingService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        // Каждый тест получает новые fake-объекты и новый сервис.
        _eventRepository = new FakeEventRepository { EventExists = true, AvailableSeats = 20 };
        _bookingRepository = new FakeBookingRepository();
        _paymentService = new FakePaymentService();
        _clock = new FakeClock { UtcNow = s_now };
        _idGenerator = new FakeBookingIdGenerator { NextId = s_bookingId };

        _service = new BookingService(
            _eventRepository,
            _bookingRepository,
            _paymentService,
            _clock,
            _idGenerator);
    }

    // Успешное бронирование.

    [TestMethod]
    public void CreateBooking_PaymentSucceeds_ReturnsConfirmedBooking()
    {
        // Arrange
        var request = CreateRequest(seatsCount: 2, pricePerSeat: 500m);

        // Act
        var booking = _service.CreateBooking(request);

        // Assert
        Assert.AreEqual(s_bookingId, booking.Id);
        Assert.AreEqual(s_now, booking.CreatedAt);
        Assert.AreEqual(EventId, booking.EventId);
        Assert.AreEqual(CustomerEmail, booking.CustomerEmail);
        Assert.AreEqual(2, booking.SeatsCount);
        Assert.AreEqual(1000m, booking.TotalAmount);
        Assert.AreEqual(BookingStatus.Confirmed, booking.Status);
    }

    [TestMethod]
    public void CreateBooking_PaymentSucceeds_ReservesRequestedSeats()
    {
        // Arrange
        var request = CreateRequest(seatsCount: 3);

        // Act
        _service.CreateBooking(request);

        // Assert
        Assert.AreEqual(1, _eventRepository.ReserveCallsCount);
        Assert.AreEqual(3, _eventRepository.LastReservedSeats);
    }

    [TestMethod]
    public void CreateBooking_PaymentSucceeds_ChargesTotalAmount()
    {
        // Arrange
        var request = CreateRequest(seatsCount: 2, pricePerSeat: 750m);

        // Act
        _service.CreateBooking(request);

        // Assert
        Assert.AreEqual(1, _paymentService.ChargeCallsCount);
        Assert.AreEqual(1500m, _paymentService.LastChargedAmount);
    }

    [TestMethod]
    public void CreateBooking_PaymentSucceeds_SavesReturnedBooking()
    {
        // Arrange
        var request = CreateRequest();

        // Act
        var booking = _service.CreateBooking(request);

        // Assert
        Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
        Assert.AreSame(booking, _bookingRepository.SavedBookings[0]);
    }

    // Отказ оплаты.

    [TestMethod]
    public void CreateBooking_PaymentFails_SavesBookingWithPaymentFailedStatus()
    {
        // Arrange
        _paymentService.ChargeResult = false;
        var request = CreateRequest();

        // Act
        var booking = _service.CreateBooking(request);

        // Assert
        Assert.AreEqual(BookingStatus.PaymentFailed, booking.Status);
        Assert.AreEqual(1, _bookingRepository.SavedBookings.Count);
        Assert.AreSame(booking, _bookingRepository.SavedBookings[0]);
    }

    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesReservedSeats()
    {
        // Arrange
        _paymentService.ChargeResult = false;
        var request = CreateRequest(seatsCount: 4);

        // Act
        _service.CreateBooking(request);

        // Assert
        var reserveIndex = _eventRepository.Calls.IndexOf(nameof(IEventRepository.ReserveSeats));
        var releaseIndex = _eventRepository.Calls.IndexOf(nameof(IEventRepository.ReleaseSeats));

        Assert.AreNotEqual(-1, reserveIndex, "Места должны быть зарезервированы.");
        Assert.IsTrue(releaseIndex > reserveIndex, "Освобождение должно идти после резервирования.");
        Assert.AreEqual(4, _eventRepository.LastReleasedSeats);
    }

    // Исключение платёжного сервиса.

    [TestMethod]
    public void CreateBooking_PaymentThrows_RethrowsOriginalException()
    {
        // Arrange
        var expectedException = new InvalidOperationException("Платёжный шлюз недоступен.");
        _paymentService.ExceptionToThrow = expectedException;
        var request = CreateRequest();

        // Act
        var actualException = Assert.ThrowsExactly<InvalidOperationException>(
            () => _service.CreateBooking(request));

        // Assert
        Assert.AreSame(expectedException, actualException);
    }

    [TestMethod]
    public void CreateBooking_PaymentThrows_ReleasesSeatsAndDoesNotSaveBooking()
    {
        // Arrange
        _paymentService.ExceptionToThrow = new InvalidOperationException("Платёжный шлюз недоступен.");
        var request = CreateRequest(seatsCount: 2);

        // Act
        Assert.ThrowsExactly<InvalidOperationException>(() => _service.CreateBooking(request));

        // Assert
        Assert.AreEqual(1, _eventRepository.ReleaseCallsCount);
        Assert.AreEqual(2, _eventRepository.LastReleasedSeats);
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count);
    }

    // Валидация.

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeatsCount_ThrowsAndCallsNothing(int seatsCount)
    {
        // Arrange
        var request = CreateRequest(seatsCount: seatsCount);

        // Act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _service.CreateBooking(request));

        // Assert
        AssertNoExternalCalls();
    }

    [TestMethod]
    public void CreateBooking_NullRequest_ThrowsArgumentNullException()
    {
        // Act and Assert
        Assert.ThrowsExactly<ArgumentNullException>(() => _service.CreateBooking(null!));
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("no-at-sign")]
    public void CreateBooking_InvalidEmail_ThrowsArgumentException(string email)
    {
        // Arrange
        var request = CreateRequest(customerEmail: email);

        // Act and Assert
        Assert.ThrowsExactly<ArgumentException>(() => _service.CreateBooking(request));
    }

    // Проверка доступности.

    [TestMethod]
    public void CreateBooking_EventDoesNotExist_ThrowsAndDoesNotReservePayOrSave()
    {
        // Arrange
        _eventRepository.EventExists = false;
        var request = CreateRequest();

        // Act
        Assert.ThrowsExactly<InvalidOperationException>(() => _service.CreateBooking(request));

        // Assert
        AssertNoReservationPaymentOrSave();
    }

    [TestMethod]
    public void CreateBooking_NotEnoughSeats_ThrowsAndDoesNotReservePayOrSave()
    {
        // Arrange
        _eventRepository.AvailableSeats = 1;
        var request = CreateRequest(seatsCount: 2);

        // Act
        Assert.ThrowsExactly<InvalidOperationException>(() => _service.CreateBooking(request));

        // Assert
        AssertNoReservationPaymentOrSave();
    }

    // Расчёт суммы.

    [DataTestMethod]
    [DataRow(1, 150, 150)]
    [DataRow(4, 275, 1100)]
    [DataRow(7, 1990, 13930)]
    [DataRow(10, 99, 990)]
    public void CreateBooking_VariousSeatsAndPrices_ReturnsCorrectTotalAmount(
        int seatsCount,
        int pricePerSeat,
        int expectedTotal)
    {
        // Arrange
        var request = CreateRequest(seatsCount: seatsCount, pricePerSeat: pricePerSeat);

        // Act
        var booking = _service.CreateBooking(request);

        // Assert
        Assert.AreEqual((decimal)expectedTotal, booking.TotalAmount);
    }

    private static BookingRequest CreateRequest(
        int seatsCount = 2,
        decimal pricePerSeat = 500m,
        string customerEmail = CustomerEmail)
    {
        return new BookingRequest(EventId, customerEmail, seatsCount, pricePerSeat);
    }

    private void AssertNoExternalCalls()
    {
        Assert.AreEqual(0, _eventRepository.Calls.Count, "Репозиторий мероприятий не должен вызываться.");
        Assert.AreEqual(0, _paymentService.ChargeCallsCount, "Оплата не должна вызываться.");
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count, "Бронирование не должно сохраняться.");
        Assert.AreEqual(0, _idGenerator.CreateCallsCount, "Идентификатор не должен создаваться.");
    }

    private void AssertNoReservationPaymentOrSave()
    {
        Assert.AreEqual(0, _eventRepository.ReserveCallsCount, "Места не должны резервироваться.");
        Assert.AreEqual(0, _paymentService.ChargeCallsCount, "Оплата не должна вызываться.");
        Assert.AreEqual(0, _bookingRepository.SavedBookings.Count, "Бронирование не должно сохраняться.");
    }
}