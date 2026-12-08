using Microsoft.Data.SqlClient;
using Project_02_nov.DataAccess;
using Project_02_nov.Models;

namespace Project_02_nov.Repository;

internal class BusRepository
{
    public void Save(Bus bus)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("INSERT INTO dbo.Buses (BusNumber, TotalSeats, AvailableSeats, RouteId) VALUES (@number, @total, @available, @route);", connection);
        command.Parameters.AddWithValue("@number", bus.BusNumber); command.Parameters.AddWithValue("@total", bus.TotalSeats);
        command.Parameters.AddWithValue("@available", bus.AvailableSeats);
        command.Parameters.AddWithValue("@route", (object?)bus.RouteId ?? DBNull.Value);
        connection.Open(); command.ExecuteNonQuery();
    }

    public List<Bus> GetAll()
    {
        var buses = new List<Bus>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT BusNumber, TotalSeats, AvailableSeats, RouteId FROM dbo.Buses ORDER BY BusNumber;", connection);
        connection.Open(); using var reader = command.ExecuteReader();
        while (reader.Read()) buses.Add(ReadBus(reader));
        return buses;
    }

    public Bus? FindByNumber(string number)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT BusNumber, TotalSeats, AvailableSeats, RouteId FROM dbo.Buses WHERE BusNumber=@number;", connection);
        command.Parameters.AddWithValue("@number", number);
        connection.Open(); using var reader = command.ExecuteReader();
        return reader.Read() ? ReadBus(reader) : null;
    }

    private static Bus ReadBus(SqlDataReader reader) => new(
        reader.GetString(0), reader.GetInt32(1), reader.GetInt32(2), reader.IsDBNull(3) ? null : reader.GetString(3));

    public bool Update(Bus bus)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("UPDATE dbo.Buses SET TotalSeats=@total, AvailableSeats=@available, RouteId=@route WHERE BusNumber=@number;", connection);
        command.Parameters.AddWithValue("@number", bus.BusNumber); command.Parameters.AddWithValue("@total", bus.TotalSeats);
        command.Parameters.AddWithValue("@available", bus.AvailableSeats); command.Parameters.AddWithValue("@route", (object?)bus.RouteId ?? DBNull.Value);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }

    // Keep buses that have booking history; the foreign key also protects this rule.
    public bool Delete(string number)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Buses WHERE BusNumber=@number AND NOT EXISTS (SELECT 1 FROM dbo.Bookings WHERE BusNumber=@number);", connection);
        command.Parameters.AddWithValue("@number", number);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }
}
