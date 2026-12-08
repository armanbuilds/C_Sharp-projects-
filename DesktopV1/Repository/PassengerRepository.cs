using Microsoft.Data.SqlClient;
using Project_02_nov.DataAccess;
using Project_02_nov.Models;

namespace Project_02_nov.Repository;

internal class PassengerRepository
{
    public void Save(Passenger passenger)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("INSERT INTO dbo.Passengers (PassengerId, Name, Age) VALUES (@id, @name, @age);", connection);
        command.Parameters.AddWithValue("@id", passenger.passengerId);
        command.Parameters.AddWithValue("@name", passenger.name);
        command.Parameters.AddWithValue("@age", passenger.age);
        connection.Open(); command.ExecuteNonQuery();
    }

    public List<Passenger> GetAll()
    {
        var passengers = new List<Passenger>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT PassengerId, Name, Age FROM dbo.Passengers ORDER BY PassengerId;", connection);
        connection.Open(); using var reader = command.ExecuteReader();
        while (reader.Read()) passengers.Add(new Passenger(reader.GetString(0), reader.GetString(1), reader.GetInt32(2)));
        return passengers;
    }

    public Passenger? FindById(string id)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT PassengerId, Name, Age FROM dbo.Passengers WHERE PassengerId=@id;", connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open(); using var reader = command.ExecuteReader();
        return reader.Read() ? new Passenger(reader.GetString(0), reader.GetString(1), reader.GetInt32(2)) : null;
    }

    public bool Update(Passenger passenger)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("UPDATE dbo.Passengers SET Name=@name, Age=@age WHERE PassengerId=@id;", connection);
        command.Parameters.AddWithValue("@id", passenger.passengerId); command.Parameters.AddWithValue("@name", passenger.name);
        command.Parameters.AddWithValue("@age", passenger.age);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }

    public bool Delete(string id)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Passengers WHERE PassengerId=@id AND NOT EXISTS (SELECT 1 FROM dbo.Bookings WHERE PassengerId=@id);", connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }
}
