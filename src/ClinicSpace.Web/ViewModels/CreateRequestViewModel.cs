using System.ComponentModel.DataAnnotations;
using ClinicSpace.Web.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ClinicSpace.Web.ViewModels;

public class CreateRequestViewModel : IValidatableObject
{
    // Shown read-only; always filled from the sign-in cookie, never from the form
    [BindNever, ValidateNever] public string RequesterName { get; set; } = string.Empty;
    [BindNever, ValidateNever] public string RequesterEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a cost code")]
    [StringLength(20, ErrorMessage = "Cost code must be 20 characters or fewer")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$", ErrorMessage = "Cost code can only contain letters, numbers and hyphens")]
    [Display(Name = "Cost code")]
    public string CostCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the budget holder's name")]
    [StringLength(200)]
    [Display(Name = "Budget holder name")]
    public string BudgetHolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the budget holder's email address")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    [StringLength(256)]
    [Display(Name = "Budget holder email address")]
    public string BudgetHolderEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a region")]
    [Display(Name = "Region")]
    public int? RegionId { get; set; }

    [Required(ErrorMessage = "Select a site")]
    [Display(Name = "Site")]
    public int? SiteId { get; set; }

    [Required(ErrorMessage = "Select a building")]
    [Display(Name = "Building")]
    public int? BuildingId { get; set; }

    [Required(ErrorMessage = "Enter a start date and time")]
    [Display(Name = "Start date and time")]
    public DateTime? Start { get; set; }

    [Required(ErrorMessage = "Enter an end date and time")]
    [Display(Name = "End date and time")]
    public DateTime? End { get; set; }

    [Required(ErrorMessage = "Select whether a sink is required")]
    [Display(Name = "Sink required")]
    public bool? SinkRequired { get; set; }

    [Required(ErrorMessage = "Select whether a clinical couch is required")]
    [Display(Name = "Clinical couch required")]
    public bool? CouchRequired { get; set; }

    [StringLength(1000, ErrorMessage = "Additional requirements must be 1000 characters or fewer")]
    [Display(Name = "Additional requirements (optional)")]
    public string? AdditionalRequirements { get; set; }

    [MustBeTrue(ErrorMessage = "You must accept the terms and conditions")]
    public bool AcceptTerms { get; set; }

    // Rules that compare two fields
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Start.HasValue && End.HasValue && End <= Start)
            yield return new ValidationResult(
                "The end date and time must be after the start date and time",
                new[] { nameof(End) });
    }
}