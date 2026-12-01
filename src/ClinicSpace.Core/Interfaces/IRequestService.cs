using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using ClinicSpace.Core.Models;

namespace ClinicSpace.Core.Interfaces;

public interface IRequestService
{
    // Requester
    Task<ClinicalSpaceRequest> CreateAsync(CreateRequestCommand command);
    Task<IReadOnlyList<ClinicalSpaceRequest>> GetForRequesterAsync(int requesterId);
    Task<ClinicalSpaceRequest> GetForRequesterByIdAsync(int requestId, int requesterId);

    // Admin
    Task<IReadOnlyList<ClinicalSpaceRequest>> GetAllAsync(RequestStatusId? status, string? sort);
    Task<ClinicalSpaceRequest> GetByIdAsync(int requestId);
    Task<ClinicalSpaceRequest> DecideAsync(DecisionCommand command);
}