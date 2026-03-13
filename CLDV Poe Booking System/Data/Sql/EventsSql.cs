using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;
using Microsoft.Data.SqlClient;

namespace CLDV_Poe_Booking_System.Data.Sql;

/// <summary>
/// SQL data service responsible for all event-related database operations.
/// This class implements the IEventsSql contract.
/// </summary>
public class EventsSql : IEventsSql
{
    // Factory used to create SQL Server database connections.
    private readonly SqlConnectionFactory _sqlConnection;

    /// <summary>
    /// Constructor for EventsSql.
    /// </summary>
    /// <param name="sqlConnection">
    /// Factory used to create SQL connections.
    /// </param>
    public EventsSql(SqlConnectionFactory sqlConnection)
    {
        _sqlConnection = sqlConnection;
    }

    /// <summary>
    /// Retrieves all event records together with their related venue names.
    /// </summary>
    /// <returns>
    /// A list containing all events.
    /// </returns>
    public async Task<List<Events>> ReadEventsAsync()
    {
        const string selectStatement = @"
            SELECT
                e.EventId,
                e.EventName,
                e.EventDate,
                v.VenueName
            FROM Events e
            INNER JOIN Venues v ON e.VenueId = v.VenueId";

        var events = new List<Events>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var eventRow = new Events
            {
                EventId = (int)reader["EventId"],
                EventName = reader["EventName"].ToString()!,
                EventDate = (DateTime)reader["EventDate"],
                Venue = new Venues
                {
                    VenueName = reader["VenueName"].ToString()!
                }
            };

            events.Add(eventRow);
        }

        return events;
    }

    /// <summary>
    /// Retrieves a single event record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the event.</param>
    /// <returns>
    /// The event if found, otherwise null.
    /// </returns>
    public async Task<Events?> GetEventsByIdAsync(int id)
    {
        const string selectStatement = @"
            SELECT *
            FROM Events
            WHERE EventId = @EventId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        cmd.Parameters.AddWithValue("@EventId", id);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Events
            {
                EventId = (int)reader["EventId"],
                EventName = reader["EventName"].ToString()!,
                EventDate = (DateTime)reader["EventDate"],
                VenueId = (int)reader["VenueId"]
            };
        }

        return null;
    }

    /// <summary>
    /// Inserts a new event record into the database.
    /// </summary>
    /// <param name="events">The event object to be created.</param>
    public async Task CreateEventsAsync(Events events)
    {
        const string insertStatement = @"
            INSERT INTO Events
                (EventName, EventDate, VenueId)
            VALUES
                (@EventName, @EventDate, @VenueId)";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(insertStatement, conn);

        cmd.Parameters.AddWithValue("@EventName", events.EventName);
        cmd.Parameters.AddWithValue("@EventDate", (object?)events.EventDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@VenueId", events.VenueId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Updates an existing event record.
    /// </summary>
    /// <param name="events">The event object containing updated values.</param>
    public async Task UpdateEventsAsync(Events events)
    {
        const string updateStatement = @"
            UPDATE Events
            SET
                EventName = @EventName,
                EventDate = @EventDate,
                VenueId = @VenueId
            WHERE EventId = @EventId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(updateStatement, conn);

        cmd.Parameters.AddWithValue("@EventName", events.EventName);
        cmd.Parameters.AddWithValue("@EventDate", (object?)events.EventDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@VenueId", events.VenueId);
        cmd.Parameters.AddWithValue("@EventId", events.EventId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Deletes an event record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the event.</param>
    public async Task DeleteEventsAsync(int id)
    {
        const string deleteStatement = @"
            DELETE FROM Events
            WHERE EventId = @EventId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(deleteStatement, conn);

        cmd.Parameters.AddWithValue("@EventId", id);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Retrieves all venues for use in the event dropdown list.
    /// </summary>
    /// <returns>
    /// A list containing all venue records.
    /// </returns>
    public async Task<List<Venues>> GetAllVenuesAsync()
    {
        const string selectStatement = @"
            SELECT VenueId, VenueName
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
                VenueName = reader["VenueName"].ToString()!
            };

            venues.Add(venue);
        }

        return venues;
    }
}