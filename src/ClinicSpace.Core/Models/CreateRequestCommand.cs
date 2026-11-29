namespace ClinicSpace.Core.Models;

// Everything needed to create a request. 
public record CreateRequestCommand(
    int RequesterId,
    string CostCode,
    string BudgetHolderName,
    string BudgetHolderEmail,
    int RegionId,
    int SiteId,
    int BuildingId,
    DateTime StartUtc,
    DateTime EndUtc,
    bool SinkRequired,
    bool CouchRequired,
    string? AdditionalRequirements,
    bool TermsAccepted);