using ClinicSpace.Core.Exceptions;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using ClinicSpace.Web.Extensions;
using ClinicSpace.Core.Helpers;
using ClinicSpace.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Web.Controllers;

[Authorize(Roles = "Requester")]
public class RequestsController : Controller
{
    private readonly IRequestService _requests;

    public RequestsController(IRequestService requests) => _requests = requests;

    // GET /Requests  (My Requests)
    public async Task<IActionResult> Index()
    {
        var myRequests = await _requests.GetForRequesterAsync(User.GetUserId());
        return View(myRequests);
    }

    // GET /Requests/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var request = await _requests.GetForRequesterByIdAsync(id, User.GetUserId());
            return View(request);
        }
        catch (NotFoundException)
        {
            return NotFound();   // also used when it's someone else's request
        }
    }

    // GET /Requests/Create
    [HttpGet]
    public IActionResult Create()
    {
        var model = new CreateRequestViewModel();
        FillRequesterDetails(model);
        return View(model);
    }

    // POST /Requests/Create
    [HttpPost]
    public async Task<IActionResult> Create(CreateRequestViewModel model)
    {
        FillRequesterDetails(model);

        if (model.Start.HasValue && !UkTime.IsValid(model.Start.Value))
            ModelState.AddModelError(nameof(model.Start), "That time doesn't exist because the clocks go forward. Choose another time.");
        if (model.End.HasValue && !UkTime.IsValid(model.End.Value))
            ModelState.AddModelError(nameof(model.End), "That time doesn't exist because the clocks go forward. Choose another time.");

        if (!ModelState.IsValid)
            return View(model);

        var command = new CreateRequestCommand(
            RequesterId: User.GetUserId(),
            CostCode: model.CostCode,
            BudgetHolderName: model.BudgetHolderName,
            BudgetHolderEmail: model.BudgetHolderEmail,
            RegionId: model.RegionId!.Value,
            SiteId: model.SiteId!.Value,
            BuildingId: model.BuildingId!.Value,
            StartUtc: UkTime.ToUtc(model.Start!.Value),
            EndUtc: UkTime.ToUtc(model.End!.Value),
            SinkRequired: model.SinkRequired!.Value,
            CouchRequired: model.CouchRequired!.Value,
            AdditionalRequirements: model.AdditionalRequirements,
            TermsAccepted: model.AcceptTerms);

        try
        {
            var request = await _requests.CreateAsync(command);
            TempData["Success"] = $"Request {request.Reference} has been submitted.";
            return RedirectToAction(nameof(Details), new { id = request.Id });   // Post-Redirect-Get
        }
        catch (BusinessRuleException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    private void FillRequesterDetails(CreateRequestViewModel model)
    {
        model.RequesterName = User.GetFullName();
        model.RequesterEmail = User.GetEmail();
    }
}