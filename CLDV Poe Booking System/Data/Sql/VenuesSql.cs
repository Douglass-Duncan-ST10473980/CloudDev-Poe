using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;
using Microsoft.Data.SqlClient;

namespace CLDV_Poe_Booking_System.Data.Sql;

/// <summary>
/// SQL data service responsible for all venue-related database operations.
/// This class implements the IVenuesSql contract.
/// </summary>
public class VenuesSql : IVenuesSql
{
    // Factory used to create SQL Server database connections.
    private readonly SqlConnectionFactory _sqlConnection;

    /// <summary>
    /// Constructor for VenuesSql.
    /// </summary>
    /// <param name="sqlConnection">
    /// Factory used to create SQL connections.
    /// </param>
    public VenuesSql(SqlConnectionFactory sqlConnection)
    {
        _sqlConnection = sqlConnection;
    }

    /// <summary>
    /// Retrieves all venue records from the database.
    /// </summary>
    /// <returns>
    /// A list containing all venues.
    /// </returns>
    public async Task<List<Venues>> DisplayTableAsync()
    {
        const string selectStatement = @"
            SELECT *
            FROM Venues";

        var venues = new List<Venues>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var venue = new Venues
            {
                VenueId = (int)reader["VenueId"],
                VenueName = reader["VenueName"].ToString()!,
                VenueAddress = reader["VenueAddress"] as string,
                VenueContactEmail = reader["VenueContactEmail"] as string,
                VenueImageUrl = reader["VenueImageUrl"] as string,
                Capacity = reader["Capacity"] == DBNull.Value
                    ? 0
                    : (int)reader["Capacity"]
            };

            venues.Add(venue);
        }

        return venues;
    }

    /// <summary>
    /// Retrieves a single venue using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the venue.</param>
    /// <returns>
    /// The venue if found, otherwise null.
    /// </returns>
    public async Task<Venues?> GetVenuesByIdAsync(int id)
    {
        const string selectStatement = @"
            SELECT *
            FROM Venues
            WHERE VenueId = @VenueId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        cmd.Parameters.AddWithValue("@VenueId", id);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Venues
            {
                VenueId = (int)reader["VenueId"],
                VenueName = reader["VenueName"].ToString()!,
                VenueAddress = reader["VenueAddress"] as string,
                VenueContactEmail = reader["VenueContactEmail"] as string,
                VenueImageUrl = reader["VenueImageUrl"] as string,
                Capacity = reader["Capacity"] == DBNull.Value
                    ? 0
                    : (int)reader["Capacity"]
            };
        }

        return null;
    }

    /// <summary>
    /// Inserts a new venue record into the database.
    /// </summary>
    /// <param name="venues">The venue object to be created.</param>
    public async Task AddVenuesAsync(Venues venues)
    {
        const string insertStatement = @"
            INSERT INTO Venues
                (VenueName, VenueAddress, VenueContactEmail, VenueImageUrl, Capacity)
            VALUES
                (@VenueName, @VenueAddress, @VenueContactEmail, @VenueImageUrl, @Capacity)";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(insertStatement, conn);

        cmd.Parameters.AddWithValue("@VenueName", venues.VenueName);
        cmd.Parameters.AddWithValue("@VenueAddress", venues.VenueAddress);
        cmd.Parameters.AddWithValue("@VenueContactEmail", venues.VenueContactEmail);
        cmd.Parameters.AddWithValue("@VenueImageUrl", venues.VenueImageUrl);
        cmd.Parameters.AddWithValue("@Capacity", venues.Capacity);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Updates an existing venue record.
    /// </summary>
    /// <param name="venues">The venue object containing updated values.</param>
    public async Task UpdateVenuesAsync(Venues venues)
    {
        const string updateStatement = @"
            UPDATE Venues
            SET
                VenueName = @VenueName,
                VenueAddress = @VenueAddress,
                VenueContactEmail = @VenueContactEmail,
                VenueImageUrl = @VenueImageUrl,
                Capacity = @Capacity
            WHERE VenueId = @VenueId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(updateStatement, conn);

        cmd.Parameters.AddWithValue("@VenueId", venues.VenueId);
        cmd.Parameters.AddWithValue("@VenueName", venues.VenueName);
        cmd.Parameters.AddWithValue("@VenueAddress", venues.VenueAddress);
        cmd.Parameters.AddWithValue("@VenueContactEmail", venues.VenueContactEmail);
        cmd.Parameters.AddWithValue("@VenueImageUrl", venues.VenueImageUrl);
        cmd.Parameters.AddWithValue("@Capacity", venues.Capacity);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Deletes a venue record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the venue.</param>
    public async Task DeleteVenuesAsync(int id)
    {
        const string deleteStatement = @"
            DELETE FROM Venues
            WHERE VenueId = @VenueId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(deleteStatement, conn);

        cmd.Parameters.AddWithValue("@VenueId", id);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}