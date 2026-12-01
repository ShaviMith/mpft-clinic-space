using ClinicSpace.Infrastructure.Email;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
    private readonly TimeProvider _time;
    private readonly IEmailSender _emailSender;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<RequestService> _logger;

    public RequestService(
        ClinicSpaceDbContext db,
        TimeProvider time,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions,
        ILogger<RequestService> logger)
    {
        _db = db;
        _time = time;
        _emailSender = emailSender;
        _emailOptions = emailOptions.Value;
        _logger = logger;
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

    public async Task<IReadOnlyList<ClinicalSpaceRequest>> GetAllAsync(RequestStatusId? status, string? sort)
    {
        var query = WithDetails();

        if (status.HasValue)
            query = query.Where(r => r.StatusId == status.Value);

        query = sort == "start"
            ? query.OrderBy(r => r.StartUtc)              // soonest first
            : query.OrderByDescending(r => r.CreatedUtc); // newest submitted first (default)

        return await query.ToListAsync();
    }

    public async Task<ClinicalSpaceRequest> GetByIdAsync(int requestId) =>
        await WithDetails().SingleOrDefaultAsync(r => r.Id == requestId)
        ?? throw new NotFoundException($"Request {requestId} was not found.");

    public async Task<ClinicalSpaceRequest> DecideAsync(DecisionCommand c)
    {
        if (c.Decision is not (RequestStatusId.Accepted or RequestStatusId.Rejected))
            throw new BusinessRuleException("A decision must be either Accept or Reject.");

        if (c.Decision == RequestStatusId.Rejected && string.IsNullOrWhiteSpace(c.Notes))
            throw new BusinessRuleException("Enter a reason when rejecting a request.");

        // Tracked (not AsNoTracking), because we're going to change it
        var request = await _db.ClinicalSpaceRequests
            .Include(r => r.Requester)
            .Include(r => r.Building).ThenInclude(b => b.Site).ThenInclude(s => s.Region)
            .SingleOrDefaultAsync(r => r.Id == c.RequestId)
            ?? throw new NotFoundException($"Request {c.RequestId} was not found.");

        if (request.StatusId != RequestStatusId.Submitted)
            throw new BusinessRuleException(
                $"Request {request.Reference} has already been {request.StatusId.ToString().ToLowerInvariant()}.");

        var now = _time.GetUtcNow().UtcDateTime;
        var previousStatus = request.StatusId;

        request.StatusId = c.Decision;
        request.DecidedByUserId = c.AdminUserId;
        request.DecidedUtc = now;
        request.DecisionNotes = string.IsNullOrWhiteSpace(c.Notes) ? null : c.Notes.Trim();
        request.UpdatedUtc = now;

        _db.RequestStatusHistory.Add(new RequestStatusHistory
        {
            RequestId = request.Id,
            FromStatusId = previousStatus,
            ToStatusId = c.Decision,
            ChangedByUserId = c.AdminUserId,
            ChangedUtc = now
        });

        try
        {
            await _db.SaveChangesAsync();   // RowVersion is checked here
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new BusinessRuleException(
                "This request has just been processed by another administrator. Refresh to see the latest status.");
        }

        // Notify only after the decision is safely saved. A failed email must not undo the decision.
        try
        {
            await _emailSender.SendAsync(EmailTemplates.Decision(request, _emailOptions.AppBaseUrl));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Decision for {Reference} was saved but the email notification failed", request.Reference);
        }

        return request;
    }


    // Read-only query with everything a list or details page needs
    private IQueryable<ClinicalSpaceRequest> WithDetails() =>
        _db.ClinicalSpaceRequests
            .AsNoTracking()
            .Include(r => r.Requester)
            .Include(r => r.DecidedByUser)
            .Include(r => r.Building).ThenInclude(b => b.Site).ThenInclude(s => s.Region);
}