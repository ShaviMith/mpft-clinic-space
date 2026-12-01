using ClinicSpace.Core.Entities;

namespace ClinicSpace.Web.ViewModels;

public class AdminRequestDetailsViewModel
{
    public ClinicalSpaceRequest Request { get; set; } = null!;
    public DecisionViewModel Decision { get; set; } = new();
}