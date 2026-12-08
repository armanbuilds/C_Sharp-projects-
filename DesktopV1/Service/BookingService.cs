using Project_02_nov.Models;
using Project_02_nov.Repository;

namespace Project_02_nov.Service;

internal class BookingService
{
    private readonly BookingRepository _bookingRepository = new();
    private readonly BusRepository _busRepository = new();
    private readonly PassengerRepository _passengerRepository = new();

    public bool BookingIdExists(string bookingId) =>
        !string.IsNullOrWhiteSpace(bookingId) && _bookingRepository.FindById(bookingId.Trim()) is not null;

    public string GenerateNextBookingId()
    {
        int nextNumber = _bookingRepository.GetAll().Count + 101;
        string id = $"BK-{nextNumber}";
        while (BookingIdExists(id))
        {
            id = $"BK-{++nextNumber}";
        }

        return id;
    }

    public Booking? BookTicket(string passengerId, string busNumber, string? customBookingId = null) =>
        BookTicket(passengerId, busNumber, 1, customBookingId);

    public Booking? BookTicket(string passengerId, string busNumber, int ticketsBooked, string? customBookingId = null)
    {
        if (string.IsNullOrWhiteSpace(passengerId) || string.IsNullOrWhiteSpace(busNumber) || ticketsBooked <= 0)
            return null;

        passengerId = passengerId.Trim();
        busNumber = busNumber.Trim();
        string bookingId = string.IsNullOrWhiteSpace(customBookingId) ? GenerateNextBookingId() : customBookingId.Trim();
        if (BookingIdExists(bookingId) || _passengerRepository.FindById(passengerId) is null)
        {
            return null;
        }


        Booking? booking = _bookingRepository.BookTicket(bookingId, passengerId, busNumber, ticketsBooked);
        if (booking is not null) DeleteCancelledBookingsForPassenger(passengerId);
        return booking;
    }

    public bool CancelBooking(string bookingId) =>
        !string.IsNullOrWhiteSpace(bookingId) && _bookingRepository.Cancel(bookingId.Trim());

    public Booking? FindBookingById(string bookingId) =>
        string.IsNullOrWhiteSpace(bookingId) ? null : _bookingRepository.FindById(bookingId.Trim());

    public List<Booking> GetBookingsByPassengerId(string passengerId) =>
        string.IsNullOrWhiteSpace(passengerId) ? new List<Booking>() : _bookingRepository.GetByPassengerId(passengerId.Trim());

    public void DeleteCancelledBooking(string bookingId)
    {
        if (!string.IsNullOrWhiteSpace(bookingId)) _bookingRepository.DeleteCancelled(bookingId.Trim());
    }

    private void DeleteCancelledBookingsForPassenger(string passengerId)
    {
        foreach (Booking booking in _bookingRepository.GetByPassengerId(passengerId))
            if (booking.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                _bookingRepository.DeleteCancelled(booking.BookingId);
    }

    public List<Booking> GetAllBookings() => _bookingRepository.GetAll();
}
