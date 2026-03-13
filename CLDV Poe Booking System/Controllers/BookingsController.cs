using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;
using CLDV_Poe_Booking_System.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CLDV_Poe_Booking_System.Controllers;

/// <summary>
/// Handles all booking-related requests, including displaying,
/// creating, editing and deleting booking records.
/// </summary>
public class BookingsController : Controller
{
    // Dependency used to access booking data operations.
    private readonly IBookingsSql _bookingsSql;

    /// <summary>
    /// Constructor for the BookingsController.
    /// Uses dependency injection to receive the booking data service.
    /// </summary>
    /// <param name="bookingsSql">
    /// Service responsible for booking database operations.
    /// </param>
    public BookingsController(IBookingsSql bookingsSql)
    {
        _bookingsSql = bookingsSql;
    }

    /// <summary>
    /// Displays a list of all bookings.
    /// </summary>
    /// <returns>
    /// The Index view populated with all booking records.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var bookings = await _bookingsSql.ReadAsync();
        return View(bookings);
    }

    /// <summary>
    /// Loads the Create Booking page.
    /// Populates the dropdown lists required by the form.
    /// </summary>
    /// <returns>
    /// The Create view with an empty booking object
    /// and all supporting lookup data.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new BookingsViewModel
        {
            Booking = new Bookings(),
            EventsList = await _bookingsSql.GetAllEventsAsync(),
            StatusList = await _bookingsSql.GetAllBookingStatusAsync(),
            CustomersList = await _bookingsSql.GetAllCustomersAsync()
        };

        return View(model);
    }

    /// <summary>
    /// Processes the submitted Create Booking form.
    /// If validation fails, the form is reloaded with its dropdown data.
    /// </summary>
    /// <param name="model">The booking view model submitted by the user.</param>
    /// <returns>
    /// Redirects to the Index page if successful,
    /// otherwise returns the Create view with validation feedback.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // The dropdown lists must be repopulated before the view is returned,
            // otherwise the form will reload without its selection data.
            model.EventsList = await _bookingsSql.GetAllEventsAsync();
            model.StatusList = await _bookingsSql.GetAllBookingStatusAsync();
            model.CustomersList = await _bookingsSql.GetAllCustomersAsync();

            return View(model);
        }

        await _bookingsSql.CreateAsync(model.Booking!);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Loads the Edit Booking page for a specific booking record.
    /// If the booking does not exist, a 404 response is returned.
    /// </summary>
    /// <param name="id">The unique identifier of the booking to edit.</param>
    /// <returns>
    /// The Edit view with the selected booking data,
    /// or NotFound if no matching booking exists.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var booking = await _bookingsSql.GetByIdAsync(id);

        if (booking == null)
        {
            return NotFound();
        }

        var model = new BookingsViewModel
        {
            Booking = booking,
            EventsList = await _bookingsSql.GetAllEventsAsync(),
            StatusList = await _bookingsSql.GetAllBookingStatusAsync(),
            CustomersList = await _bookingsSql.GetAllCustomersAsync()
        };

        return View(model);
    }

    /// <summary>
    /// Processes the submitted Edit Booking form.
    /// If validation fails, the view is returned with all required dropdown data.
    /// </summary>
    /// <param name="model">The updated booking view model submitted by the user.</param>
    /// <returns>
    /// Redirects to the Index page if the update is successful,
    /// otherwise returns the Edit view with validation feedback.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // Rebuild supporting lists so that the form can display correctly
            // after validation errors.
            model.EventsList = await _bookingsSql.GetAllEventsAsync();
            model.StatusList = await _bookingsSql.GetAllBookingStatusAsync();
            model.CustomersList = await _bookingsSql.GetAllCustomersAsync();

            return View(model);
        }

        await _bookingsSql.UpdateAsync(model.Booking!);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes a booking record based on its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the booking to delete.</param>
    /// <returns>
    /// Redirects to the Index page after deletion.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookingsSql.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}