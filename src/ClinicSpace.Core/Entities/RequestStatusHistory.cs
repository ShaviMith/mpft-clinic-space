using ClinicSpace.Core.Enums;

namespace ClinicSpace.Core.Entities;

public class RequestStatusHistory
{
    public int Id { get; set; }

    public int RequestId { get; set; }
    public ClinicalSpaceRequest Request { get; set; } = null!;

    public RequestStatusId? FromStatusId { get; set; }   // null when 1st submitted
    public RequestStatusId ToStatusId { get; set; }

    public int ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;

    public DateTime ChangedUtc { get; set; }
}