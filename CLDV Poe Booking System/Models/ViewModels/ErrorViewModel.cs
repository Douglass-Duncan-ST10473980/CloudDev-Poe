namespace CLDV_Poe_Booking_System.Models.ViewModels;

/// <summary>
/// ViewModel used for displaying error information.
/// This model is used by the Error view to show the request identifier.
/// </summary>
public class ErrorViewModel
{
    /// <summary>
    /// Stores the request identifier used for debugging.
    /// </summary>
    public string? RequestId { get; set; }

    /// <summary>
    /// Indicates whether the request identifier should be displayed.
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}