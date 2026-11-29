using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using ClinicSpace.Core.Exceptions;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using ClinicSpace.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Services;

public class RequestService : IRequestService
{
    private readonly ClinicSpaceDbContext _db;
    private readonly TimeProvider _time;   // injectable clock

    public RequestService(ClinicSpaceDbContext db, TimeProvider time)
    {
        _db = db;
        _time = time;
    }

    public async Task<ClinicalSpaceRequest> CreateAsync(CreateRequestCommand c)
    {
        var now = _time.GetUtcNow().UtcDateTime;

        // Business rules
        if (!c.TermsAccepted)
            throw new BusinessRuleException("You must accept the terms and conditions.");

        if (c.StartUtc <= now)
            throw new BusinessRuleException("The start date and time must be in the future.");

        if (c.EndUtc <= c.StartUtc)
            throw new BusinessRuleException("The end date and time must be after the start date and time.");

       
        var locationIsValid = await _db.Buildings.AnyAsync(b =>
            b.Id == c.BuildingId &&
            b.SiteId == c.SiteId &&
            b.Site.RegionId == c.RegionId);

        if (!locationIsValid)
            throw new BusinessRuleException("The selected building does not belong to the selected site and region.");

        var request = new ClinicalSpaceRequest
        {
            RequesterId = c.RequesterId,
            CostCode = c.CostCode.Trim().ToUpperInvariant(),
            BudgetHolderName = c.BudgetHolderName.Trim(),
            BudgetHolderEmail = c.BudgetHolderEmail.Trim().ToLowerInvariant(),
            BuildingId = c.BuildingId,
            StartUtc = c.StartUtc,
            EndUtc = c.EndUtc,
            SinkRequired = c.SinkRequired,
            CouchRequired = c.CouchRequired,
            AdditionalRequirements = string.IsNullOrWhiteSpace(c.AdditionalRequirements)
                ? null
                : c.AdditionalRequirements.Trim(),
            TermsAcceptedUtc = now,
            StatusId = RequestStatusId.Submitted,
            CreatedUtc = now,
            UpdatedUtc = now
        };

        
        request.History.Add(new RequestStatusHistory
        {
            FromStatusId = null,
            ToStatusId = RequestStatusId.Submitted,
            ChangedByUserId = c.RequesterId,
            ChangedUtc = now
        });

        _db.ClinicalSpaceRequests.Add(request);
        await _db.SaveChangesAsync();   // request + history saved 

        return request;
    }

    public async Task<IReadOnlyList<ClinicalSpaceRequest>> GetForRequesterAsync(int requesterId) =>
        await WithDetails()
            .Where(r => r.RequesterId == requesterId)
            .OrderByDescending(r => r.CreatedUtc)
            .ToListAsync();

    public async Task<ClinicalSpaceRequest> GetForRequesterByIdAsync(int requestId, int requesterId) =>
        await WithDetails()
            .SingleOrDefaultAsync(r => r.Id == requestId && r.RequesterId == requesterId)
        ?? throw new NotFoundException($"Request {requestId} was not found.");

    // Read-only query with everything a list or details page needs
    private IQueryable<ClinicalSpaceRequest> WithDetails() =>
        _db.ClinicalSpaceRequests
            .AsNoTracking()
            .Include(r => r.Requester)
            .Include(r => r.DecidedByUser)
            .Include(r => r.Building).ThenInclude(b => b.Site).ThenInclude(s => s.Region);
}