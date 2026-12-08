using Microsoft.Data.SqlClient;
using Project_02_nov.DataAccess;
using Project_02_nov.Models;

namespace Project_02_nov.Repository;

internal class RouteRepository
{
    public void Save(Route route)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("INSERT INTO dbo.Routes (RouteId, StartingRoute, Destination, Fare) VALUES (@id, @start, @destination, @fare);", connection);
        command.Parameters.AddWithValue("@id", route.RouteId);
        command.Parameters.AddWithValue("@start", route.StartingRoute);
        command.Parameters.AddWithValue("@destination", route.Destination);
        command.Parameters.AddWithValue("@fare", route.Fare);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public List<Route> GetAll()
    {
        var routes = new List<Route>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT RouteId, StartingRoute, Destination, Fare FROM dbo.Routes ORDER BY RouteId;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            routes.Add(new Route(reader.GetString(0), reader.GetString(1), reader.GetString(2), Convert.ToDouble(reader.GetDecimal(3))));
        return routes;
    }

    public Route? FindById(string id)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT RouteId, StartingRoute, Destination, Fare FROM dbo.Routes WHERE RouteId = @id;", connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? new Route(reader.GetString(0), reader.GetString(1), reader.GetString(2), Convert.ToDouble(reader.GetDecimal(3))) : null;
    }

    public bool UpdateFare(string id, double fare) => ExecuteUpdate(
        "UPDATE dbo.Routes SET Fare = @fare WHERE RouteId = @id;", id, fare, null, null);

    public bool UpdateDetails(string id, string start, string destination) => ExecuteUpdate(
        "UPDATE dbo.Routes SET StartingRoute = @start, Destination = @destination WHERE RouteId = @id;", id, null, start, destination);

    public bool Update(string id, string start, string destination, double fare)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("UPDATE dbo.Routes SET StartingRoute=@start, Destination=@destination, Fare=@fare WHERE RouteId=@id;", connection);
        command.Parameters.AddWithValue("@id", id); command.Parameters.AddWithValue("@start", start);
        command.Parameters.AddWithValue("@destination", destination); command.Parameters.AddWithValue("@fare", fare);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }

    private static bool ExecuteUpdate(string sql, string id, double? fare, string? start, string? destination)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        if (fare.HasValue) command.Parameters.AddWithValue("@fare", fare.Value);
        if (start is not null) command.Parameters.AddWithValue("@start", start);
        if (destination is not null) command.Parameters.AddWithValue("@destination", destination);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }

    public bool Delete(string id)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Routes WHERE RouteId = @id;", connection);
        command.Parameters.AddWithValue("@id", id);
        connection.Open(); return command.ExecuteNonQuery() == 1;
    }
}
