using ClinicSpace.Core.Entities;

namespace ClinicSpace.Web.ViewModels;

public class AdminRequestListViewModel
{
    public IReadOnlyList<ClinicalSpaceRequest> Requests { get; set; } = [];
    public string Status { get; set; } = "Submitted";   // Submitted / Accepted / Rejected / All
    public string Sort { get; set; } = "submitted";     // submitted / start
}