using Microsoft.Data.SqlClient;
using Project_02_nov.DataAccess;
using Project_02_nov.Models;

namespace Project_02_nov.Repository;

internal class BookingRepository
{
    //public void Save(Booking booking)
    //{
    //    using var connection = Database.CreateConnection();
    //    using var command = new SqlCommand("INSERT INTO dbo.Bookings (BookingId, PassengerId, BusNumber, FareAtBooking, Status, TicketsBooked) VALUES (@id, @passenger, @bus, @fare, @status, @tickets);", connection);
    //    AddBookingParameters(command, booking);
    //    connection.Open(); command.ExecuteNonQuery();
    //}


    public bool Save(Booking booking)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("INSERT INTO dbo.Bookings (BookingId, PassengerId, BusNumber, FareAtBooking, Status, TicketsBooked) VALUES (@id, @passenger, @bus, @fare, @status, @tickets);", connection);
        AddBookingParameters(command, booking);
        connection.Open();
        int rowsAffected = command.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            return true;
        }
        return false;
    }

    private static void AddBookingParameters(SqlCommand command, Booking booking)
    {
        command.Parameters.AddWithValue("@id", booking.BookingId);
        command.Parameters.AddWithValue("@passenger", booking.PassengerId);
        command.Parameters.AddWithValue("@bus", booking.BusNumber);
        command.Parameters.AddWithValue("@fare", Convert.ToDecimal(booking.FareAtBooking));
        command.Parameters.AddWithValue("@status", booking.Status);
        command.Parameters.AddWithValue("@tickets", booking.TicketsBooked);
    }

    private static Booking ReadBooking(SqlDataReader reader) => new(
        reader.GetString(0), reader.GetString(1), reader.GetString(2),
        Convert.ToDouble(reader.GetDecimal(3)), reader.GetString(4), reader.GetInt32(5));

    public List<Booking> GetAll()
    {
        var bookings = new List<Booking>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT BookingId, PassengerId, BusNumber, FareAtBooking, Status, TicketsBooked FROM dbo.Bookings ORDER BY BookingId;", connection);
        connection.Open(); using var reader = command.ExecuteReader();
        while (reader.Read()) bookings.Add(ReadBooking(reader));
        return bookings;
    }

    public Booking? FindById(string id)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT BookingId, PassengerId, BusNumber, FareAtBooking, Status, TicketsBooked FROM dbo.Bookings WHERE BookingId=@id;", connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open(); using var reader = command.ExecuteReader();
        return reader.Read() ? ReadBooking(reader) : null;
    }

    public List<Booking> GetByPassengerId(string passengerId)
    {
        var bookings = new List<Booking>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT BookingId, PassengerId, BusNumber, FareAtBooking, Status, TicketsBooked FROM dbo.Bookings WHERE PassengerId=@passenger ORDER BY BookingId;", connection);
        command.Parameters.AddWithValue("@passenger", passengerId);
        connection.Open(); using var reader = command.ExecuteReader();
        while (reader.Read()) bookings.Add(ReadBooking(reader));
        return bookings;
    }

    // Seat reservation and booking insertion are one transaction, so they commit or roll back together.
    public Booking? BookTicket(string bookingId, string passengerId, string busNumber, int tickets)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            decimal fare;
            using (var fareCommand = new SqlCommand(
                "SELECT r.Fare FROM dbo.Buses b INNER JOIN dbo.Routes r ON r.RouteId=b.RouteId WHERE b.BusNumber=@bus;", connection, transaction))
            {
                fareCommand.Parameters.AddWithValue("@bus", busNumber);
                var result = fareCommand.ExecuteScalar();
                if (result is null || result == DBNull.Value) { transaction.Rollback(); return null; }
                fare = (decimal)result;
            }

            using (var seatCommand = new SqlCommand(
                "UPDATE dbo.Buses SET AvailableSeats=AvailableSeats-@tickets WHERE BusNumber=@bus AND AvailableSeats>=@tickets;", connection, transaction))
            {
                seatCommand.Parameters.AddWithValue("@bus", busNumber);
                seatCommand.Parameters.AddWithValue("@tickets", tickets);
                if (seatCommand.ExecuteNonQuery() != 1) { transaction.Rollback(); return null; }
            }

            var booking = new Booking(bookingId, passengerId, busNumber, Convert.ToDouble(fare), "Confirmed", tickets);
            using (var insertCommand = new SqlCommand(
                "INSERT INTO dbo.Bookings (BookingId, PassengerId, BusNumber, FareAtBooking, Status, TicketsBooked) VALUES (@id,@passenger,@bus,@fare,@status,@tickets);", connection, transaction))
            {
                AddBookingParameters(insertCommand, booking);
                insertCommand.ExecuteNonQuery();
            }
            transaction.Commit();
            return booking;
        }
        catch
        {
            try { transaction.Rollback(); } catch { }
            throw;
        }
    }

    public bool Cancel(string bookingId)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            string? busNumber = null;
            int tickets = 0;
            using (var find = new SqlCommand("SELECT BusNumber, TicketsBooked FROM dbo.Bookings WITH (UPDLOCK) WHERE BookingId=@id AND Status='Confirmed';", connection, transaction))
            {
                find.Parameters.AddWithValue("@id", bookingId);
                using var reader = find.ExecuteReader();
                if (reader.Read()) { busNumber = reader.GetString(0); tickets = reader.GetInt32(1); }
            }
            if (busNumber is null) { transaction.Rollback(); return false; }
            using (var updateBooking = new SqlCommand("UPDATE dbo.Bookings SET Status='Cancelled' WHERE BookingId=@id AND Status='Confirmed';", connection, transaction))
            {
                updateBooking.Parameters.AddWithValue("@id", bookingId);
                if (updateBooking.ExecuteNonQuery() != 1) { transaction.Rollback(); return false; }
            }
            using (var updateBus = new SqlCommand("UPDATE dbo.Buses SET AvailableSeats=AvailableSeats+@tickets WHERE BusNumber=@bus AND AvailableSeats+@tickets<=TotalSeats;", connection, transaction))
            {
                updateBus.Parameters.AddWithValue("@bus", busNumber); updateBus.Parameters.AddWithValue("@tickets", tickets);
                if (updateBus.ExecuteNonQuery() != 1) throw new InvalidOperationException("Could not restore the bus seat count.");
            }
            transaction.Commit(); return true;
        }
        catch
        {
            try { transaction.Rollback(); } catch { }
            throw;
        }
    }

    public bool DeleteCancelled(string bookingId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Bookings WHERE BookingId=@id AND Status='Cancelled';", connection);
        command.Parameters.AddWithValue("@id", bookingId);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }
}
