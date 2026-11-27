using ClinicSpace.Core.Enums;

namespace ClinicSpace.Core.Entities;

public class RequestStatus
{
    public RequestStatusId Id { get; set; }
    public string Name { get; set; } = string.Empty;
}