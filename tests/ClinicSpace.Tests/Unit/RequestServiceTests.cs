using ClinicSpace.Core.Enums;
using ClinicSpace.Core.Exceptions;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using ClinicSpace.Infrastructure.Data;
using ClinicSpace.Infrastructure.Email;
using ClinicSpace.Infrastructure.Services;
using ClinicSpace.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace ClinicSpace.Tests.Unit;

public class RequestServiceTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly TestDatabase _database = new();
    private readonly IEmailSender _emailSender = Substitute.For<IEmailSender>();

    public void Dispose() => _database.Dispose();

    private RequestService CreateService(ClinicSpaceDbContext db) =>
        new(db,
            new FixedTimeProvider(new DateTimeOffset(Now)),
            _emailSender,
            Options.Create(new EmailOptions()),
            NullLogger<RequestService>.Instance);

    private static CreateRequestCommand ValidCommand(
        int buildingId = TestData.BuildingId,
        int siteId = TestData.SiteId,
        DateTime? start = null) =>
        new(RequesterId: TestData.RequesterId,
            CostCode: "abc-123",
            BudgetHolderName: "Sam Budget",
            BudgetHolderEmail: "Sam.Budget@test.nhs.uk",
            RegionId: TestData.RegionId,
            SiteId: siteId,
            BuildingId: buildingId,
            StartUtc: start ?? Now.AddDays(1),
            EndUtc: (start ?? Now.AddDays(1)).AddHours(2),
            SinkRequired: true,
            CouchRequired: false,
            AdditionalRequirements: "  Wheelchair access  ",
            TermsAccepted: true);

    private async Task<int> CreateSubmittedRequestAsync()
    {
        using var db = _database.CreateContext();
        var request = await CreateService(db).CreateAsync(ValidCommand());
        return request.Id;
    }

    [Fact]
    public async Task Create_ValidRequest_IsSubmittedWithAuditRowAndTidiedData()
    {
        var id = await CreateSubmittedRequestAsync();

        using var db = _database.CreateContext();
        var saved = await db.ClinicalSpaceRequests.Include(r => r.History).SingleAsync(r => r.Id == id);

        Assert.Equal(RequestStatusId.Submitted, saved.StatusId);
        Assert.Equal("ABC-123", saved.CostCode);                        // upper-cased
        Assert.Equal("sam.budget@test.nhs.uk", saved.BudgetHolderEmail); // lower-cased
        Assert.Equal("Wheelchair access", saved.AdditionalRequirements); // trimmed
        var history = Assert.Single(saved.History);
        Assert.Null(history.FromStatusId);
        Assert.Equal(RequestStatusId.Submitted, history.ToStatusId);
    }

    [Fact]
    public async Task Create_StartInThePast_IsRejected()
    {
        using var db = _database.CreateContext();
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateService(db).CreateAsync(ValidCommand(start: Now.AddHours(-1))));

        Assert.Contains("future", ex.Message);
    }

    [Fact]
    public async Task Create_BuildingFromADifferentSite_IsRejected()
    {
        using var db = _database.CreateContext();
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateService(db).CreateAsync(ValidCommand(buildingId: TestData.BuildingInOtherSiteId, siteId: TestData.SiteId)));
    }

    [Fact]
    public async Task Requester_CannotSeeAnotherUsersRequest()
    {
        var id = await CreateSubmittedRequestAsync();

        using var db = _database.CreateContext();
        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateService(db).GetForRequesterByIdAsync(id, TestData.OtherRequesterId));
    }

    [Fact]
    public async Task Accept_UpdatesStatus_AddsAuditRow_AndEmailsRequester()
    {
        var id = await CreateSubmittedRequestAsync();

        using (var db = _database.CreateContext())
        {
            await CreateService(db).DecideAsync(
                new DecisionCommand(id, TestData.AdminId, RequestStatusId.Accepted, null));
        }

        using var check = _database.CreateContext();
        var saved = await check.ClinicalSpaceRequests.Include(r => r.History).SingleAsync(r => r.Id == id);

        Assert.Equal(RequestStatusId.Accepted, saved.StatusId);
        Assert.Equal(TestData.AdminId, saved.DecidedByUserId);
        Assert.Equal(Now, saved.DecidedUtc);
        Assert.Equal(2, saved.History.Count);

        await _emailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m => m.To == TestData.RequesterEmail && m.Subject.Contains("accepted")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reject_WithoutNotes_IsRefused_AndNoEmailIsSent()
    {
        var id = await CreateSubmittedRequestAsync();

        using var db = _database.CreateContext();
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateService(db).DecideAsync(new DecisionCommand(id, TestData.AdminId, RequestStatusId.Rejected, "  ")));

        await _emailSender.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    [Fact]
    public async Task AlreadyDecidedRequest_CannotBeDecidedAgain()
    {
        var id = await CreateSubmittedRequestAsync();

        using (var db = _database.CreateContext())
        {
            await CreateService(db).DecideAsync(new DecisionCommand(id, TestData.AdminId, RequestStatusId.Accepted, null));
        }

        using var db2 = _database.CreateContext();
        var ex = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateService(db2).DecideAsync(new DecisionCommand(id, TestData.AdminId, RequestStatusId.Rejected, "Too late")));

        Assert.Contains("already", ex.Message);
    }

    [Fact]
    public async Task EmailFailure_DoesNotUndoTheDecision()
    {
        var id = await CreateSubmittedRequestAsync();
        _emailSender.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("SMTP server down")));

        using (var db = _database.CreateContext())
        {
            await CreateService(db).DecideAsync(new DecisionCommand(id, TestData.AdminId, RequestStatusId.Rejected, "No space"));
        }

        using var check = _database.CreateContext();
        var saved = await check.ClinicalSpaceRequests.SingleAsync(r => r.Id == id);
        Assert.Equal(RequestStatusId.Rejected, saved.StatusId);
    }
}