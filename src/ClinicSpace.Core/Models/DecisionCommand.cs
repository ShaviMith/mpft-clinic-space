using ClinicSpace.Core.Enums;

namespace ClinicSpace.Core.Models;

public record DecisionCommand(int RequestId, int AdminUserId, RequestStatusId Decision, string? Notes);