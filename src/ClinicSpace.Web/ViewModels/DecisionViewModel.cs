using System.ComponentModel.DataAnnotations;

namespace ClinicSpace.Web.ViewModels;

public class DecisionViewModel
{
    // "Accept" or "Reject": comes from whichever button was clicked
    [Required]
    public string Outcome { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Notes must be 1000 characters or fewer")]
    [Display(Name = "Notes for the requester (required when rejecting)")]
    public string? Notes { get; set; }
}