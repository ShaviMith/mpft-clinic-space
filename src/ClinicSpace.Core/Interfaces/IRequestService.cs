using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Models;

namespace ClinicSpace.Core.Interfaces;

public interface IRequestService
{
    Task<ClinicalSpaceRequest> CreateAsync(CreateRequestCommand command);
    Task<IReadOnlyList<ClinicalSpaceRequest>> GetForRequesterAsync(int requesterId);
    Task<ClinicalSpaceRequest> GetForRequesterByIdAsync(int requestId, int requesterId);

    
}