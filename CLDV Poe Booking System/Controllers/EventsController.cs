using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;
using CLDV_Poe_Booking_System.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CLDV_Poe_Booking_System.Controllers;

/// <summary>
/// Controller responsible for handling all event-related operations,
/// including viewing, creating, editing and deleting events.
/// </summary>
public class EventsController : Controller
{
    // Service used to perform event database operations.
    private readonly IEventsSql _eventsSql;

    /// <summary>
    /// Constructor for EventsController.
    /// Dependency injection provides the event data service.
    /// </summary>
    /// <param name="eventsSql">
    /// Interface used to access event-related SQL operations.
    /// </param>
    public EventsController(IEventsSql eventsSql)
    {
        _eventsSql = eventsSql;
    }

    /// <summary>
    /// Displays all events stored in the database.
    /// </summary>
    /// <returns>
    /// The Index view populated with event records.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var events = await _eventsSql.ReadEventsAsync();
        return View(events);
    }

    /// <summary>
    /// Loads the Create Event page.
    /// Populates the venue dropdown list required by the form.
    /// </summary>
    /// <returns>
    /// The Create view with venue lookup data.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new EventsViewModel
        {
            VenuesList = await _eventsSql.GetAllVenuesAsync()
        };

        return View(model);
    }

    /// <summary>
    /// Processes the submitted Create Event form.
    /// If validation fails, the form is returned with errors.
    /// </summary>
    /// <param name="events">Event object submitted by the user.</param>
    /// <returns>
    /// Redirects to Index if successful,
    /// otherwise reloads the Create view.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Events events)
    {
        if (!ModelState.IsValid)
        {
            return View(events);
        }

        await _eventsSql.CreateEventsAsync(events);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Loads the Edit Event page for the selected event.
    /// Returns NotFound if the event does not exist.
    /// </summary>
    /// <param name="id">The unique identifier of the event.</param>
    /// <returns>
    /// The Edit view with event data and venue list.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var eventItem = await _eventsSql.GetEventsByIdAsync(id);

        if (eventItem == null)
        {
            return NotFound();
        }

        EventsViewModel model = new EventsViewModel
        {
            Events = eventItem,
            VenuesList = await _eventsSql.GetAllVenuesAsync()
        };

        return View(model);
    }

    /// <summary>
    /// Processes the submitted Edit Event form.
    /// If validation fails, the form is returned with the current data.
    /// </summary>
    /// <param name="events">Updated event details.</param>
    /// <returns>
    /// Redirects to Index if successful,
    /// otherwise reloads the Edit view.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Events events)
    {
        if (!ModelState.IsValid)
        {
            return View(events);
        }

        await _eventsSql.UpdateEventsAsync(events);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes an event based on its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the event.</param>
    /// <returns>
    /// Redirects to Index after deletion.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _eventsSql.DeleteEventsAsync(id);

        return RedirectToAction(nameof(Index));
    }
}