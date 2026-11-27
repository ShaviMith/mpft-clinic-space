using ClinicSpace.Core.Enums;

namespace ClinicSpace.Core.Entities;

public class ClinicalSpaceRequest
{
    public int Id { get; set; }

    // Shown to users as CS-000001. Worked out from Id, not stored in the database.
    public string Reference => $"CS-{Id:D6}";

    // Who asked
    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;

    // Budget
    public string CostCode { get; set; } = string.Empty;
    public string BudgetHolderName { get; set; } = string.Empty;
    public string BudgetHolderEmail { get; set; } = string.Empty;

    // Where (Site and Region come from the Building)
    public int BuildingId { get; set; }
    public Building Building { get; set; } = null!;

    // When 
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }

    // Additional requirements
    public bool SinkRequired { get; set; }
    public bool CouchRequired { get; set; }
    public string? AdditionalRequirements { get; set; }

    public DateTime TermsAcceptedUtc { get; set; }

    // Status and decision
    public RequestStatusId StatusId { get; set; } = RequestStatusId.Submitted;
    public RequestStatus Status { get; set; } = null!;

    public int? DecidedByUserId { get; set; }
    public User? DecidedByUser { get; set; }
    public DateTime? DecidedUtc { get; set; }
    public string? DecisionNotes { get; set; }

    // Audit
    public DateTime CreatedUtc { get; set; }
    public DateTime UpdatedUtc { get; set; }

    // Stops two admins deciding the same request at the same time
    public byte[] RowVersion { get; set; } = [];

    public ICollection<RequestStatusHistory> History { get; set; } = new List<RequestStatusHistory>();
}