using Microsoft.Data.SqlClient;

namespace Project_02_nov.DataAccess;

internal static class Database
{
    private const string ConnectionString =
       "Server=localhost\\SQLEXPRESS;Database=BusManagementDb;Integrated Security=True;TrustServerCertificate=True;";

    public static SqlConnection CreateConnection() => new(ConnectionString);
}
