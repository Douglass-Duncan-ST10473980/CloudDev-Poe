using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;
using Microsoft.Data.SqlClient;

namespace CLDV_Poe_Booking_System.Data.Sql;

/// <summary>
/// SQL data service responsible for all booking-related database operations.
/// This class implements the IBookingsSql contract.
/// </summary>
public class BookingsSql : IBookingsSql
{
    // Factory used to create SQL database connections.
    private readonly SqlConnectionFactory _sqlConnection;

    /// <summary>
    /// Constructor for BookingsSql.
    /// </summary>
    /// <param name="sqlConnection">
    /// Factory used to create SQL connections.
    /// </param>
    public BookingsSql(SqlConnectionFactory sqlConnection)
    {
        _sqlConnection = sqlConnection;
    }

    /// <summary>
    /// Retrieves all bookings together with related event, customer and status information.
    /// </summary>
    /// <returns>
    /// A list of booking records.
    /// </returns>
    public async Task<List<Bookings>> ReadAsync()
    {
        const string selectStatement = @"
            SELECT 
                b.BookingsId,
                e.EventName,
                c.CustomerName,
                s.Status,
                b.NumberOfTickets,
                b.BookingDate
            FROM Bookings b
            JOIN Events e ON e.EventId = b.EventId
            JOIN Customers c ON c.CustomerId = b.CustomerId
            JOIN Status s ON s.StatusId = b.StatusId";

        var bookings = new List<Bookings>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var booking = new Bookings
            {
                BookingsId = (int)reader["BookingsId"],
                Event = new Events
                {
                    EventName = reader["EventName"].ToString()!
                },
                Customer = new Customers
                {
                    CustomerName = reader["CustomerName"].ToString()!
                },
                Statuses = new Bookingstatus
                {
                    Status = reader["Status"].ToString()!
                },
                NumberOfTickets = (int)reader["NumberOfTickets"],
                BookingDate = (DateTime)reader["BookingDate"]
            };

            bookings.Add(booking);
        }

        return bookings;
    }

    /// <summary>
    /// Creates a new booking record in the database.
    /// </summary>
    /// <param name="bookings">The booking object to insert.</param>
    public async Task CreateAsync(Bookings bookings)
    {
        const string insertStatement = @"
            INSERT INTO Bookings
                (EventId, CustomerId, StatusId, NumberOfTickets, BookingDate)
            VALUES
                (@EventId, @CustomerId, @StatusId, @NumberOfTickets, @BookingDate)";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(insertStatement, conn);

        cmd.Parameters.AddWithValue("@EventId", bookings.EventId);
        cmd.Parameters.AddWithValue("@CustomerId", bookings.CustomerId);
        cmd.Parameters.AddWithValue("@StatusId", bookings.StatusId);
        cmd.Parameters.AddWithValue("@NumberOfTickets", (object?)bookings.NumberOfTickets ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BookingDate", (object?)bookings.BookingDate ?? DBNull.Value);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Updates an existing booking record.
    /// </summary>
    /// <param name="bookings">The booking object containing updated values.</param>
    public async Task UpdateAsync(Bookings bookings)
    {
        const string updateStatement = @"
            UPDATE Bookings
            SET
                EventId = @EventId,
                CustomerId = @CustomerId,
                StatusId = @StatusId,
                NumberOfTickets = @NumberOfTickets,
                BookingDate = @BookingDate
            WHERE BookingsId = @BookingsId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(updateStatement, conn);

        cmd.Parameters.AddWithValue("@BookingsId", bookings.BookingsId);
        cmd.Parameters.AddWithValue("@EventId", bookings.EventId);
        cmd.Parameters.AddWithValue("@CustomerId", bookings.CustomerId);
        cmd.Parameters.AddWithValue("@StatusId", bookings.StatusId);
        cmd.Parameters.AddWithValue("@NumberOfTickets", (object?)bookings.NumberOfTickets ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BookingDate", (object?)bookings.BookingDate ?? DBNull.Value);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Deletes a booking record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the booking.</param>
    public async Task DeleteAsync(int id)
    {
        const string deleteStatement = @"
            DELETE FROM Bookings
            WHERE BookingsId = @BookingsId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(deleteStatement, conn);

        cmd.Parameters.AddWithValue("@BookingsId", id);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Retrieves a single booking record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the booking.</param>
    /// <returns>
    /// The booking if found, otherwise null.
    /// </returns>
    public async Task<Bookings?> GetByIdAsync(int id)
    {
        const string selectStatement = @"
            SELECT *
            FROM Bookings
            WHERE BookingsId = @BookingsId";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        cmd.Parameters.AddWithValue("@BookingsId", id);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Bookings
            {
                BookingsId = (int)reader["BookingsId"],
                EventId = (int)reader["EventId"],
                CustomerId = (int)reader["CustomerId"],
                StatusId = (int)reader["StatusId"],
                NumberOfTickets = (int)reader["NumberOfTickets"],
                BookingDate = (DateTime)reader["BookingDate"]
            };
        }

        return null;
    }

    /// <summary>
    /// Retrieves all events for use in the booking dropdown list.
    /// </summary>
    /// <returns>
    /// A list of events.
    /// </returns>
    public async Task<List<Events>> GetAllEventsAsync()
    {
        const string selectStatement = @"
            SELECT EventId, EventName
            FROM Events";

        var eventList = new List<Events>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var events = new Events
            {
                EventId = (int)reader["EventId"],
                EventName = (string)reader["EventName"]
            };

            eventList.Add(events);
        }

        return eventList;
    }

    /// <summary>
    /// Retrieves all customers for use in the booking dropdown list.
    /// </summary>
    /// <returns>
    /// A list of customers.
    /// </returns>
    public async Task<List<Customers>> GetAllCustomersAsync()
    {
        const string selectStatement = @"
            SELECT CustomerId, CustomerName
            FROM Customers";

        var customerList = new List<Customers>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var customer = new Customers
            {
                CustomerId = (int)reader["CustomerId"],
                CustomerName = (string)reader["CustomerName"]
            };

            customerList.Add(customer);
        }

        return customerList;
    }

    /// <summary>
    /// Retrieves all booking statuses for use in the booking dropdown list.
    /// </summary>
    /// <returns>
    /// A list of booking statuses.
    /// </returns>
    public async Task<List<Bookingstatus>> GetAllBookingStatusAsync()
    {
        const string selectStatement = @"
            SELECT StatusId, Status
            FROM Status";

        var statusList = new List<Bookingstatus>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var status = new Bookingstatus
            {
                StatusId = (int)reader["StatusId"],
                Status = (string)reader["Status"]
            };

            statusList.Add(status);
        }

        return statusList;
    }
}