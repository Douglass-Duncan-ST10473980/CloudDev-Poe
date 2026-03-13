using Microsoft.Data.SqlClient;

namespace CLDV_Poe_Booking_System.Data;

/// <summary>
/// Factory class responsible for creating SQL Server database connections.
/// This class centralises the connection string so that it is not repeated
/// throughout the application.
/// </summary>
public class SqlConnectionFactory
{
    // Stores the connection string retrieved from the configuration file.
    private readonly string? _connectionString;

    /// <summary>
    /// Constructor for SqlConnectionFactory.
    /// The connection string is read from appsettings.json using IConfiguration.
    /// </summary>
    /// <param name="configuration">
    /// Provides access to application configuration settings.
    /// </param>
    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnectionString");
    }

    /// <summary>
    /// Creates and returns a new SQL connection using the stored connection string.
    /// </summary>
    /// <returns>
    /// A new SqlConnection object.
    /// </returns>
    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}