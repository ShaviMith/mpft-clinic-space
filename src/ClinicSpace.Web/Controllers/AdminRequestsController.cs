using ClinicSpace.Core.Enums;
using ClinicSpace.Core.Exceptions;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using ClinicSpace.Web.Extensions;
using ClinicSpace.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminRequestsController : Controller
{
    private readonly IRequestService _requests;

    public AdminRequestsController(IRequestService requests) => _requests = requests;

    // GET /AdminRequests?status=Submitted&sort=start
    public async Task<IActionResult> Index(string? status = "Submitted", string? sort = "submitted")
    {
        RequestStatusId? filter = null;
        if (!string.Equals(status, "All", StringComparison.OrdinalIgnoreCase)
            && Enum.TryParse<RequestStatusId>(status, ignoreCase: true, out var parsed))
        {
            filter = parsed;
        }

        var model = new AdminRequestListViewModel
        {
            Requests = await _requests.GetAllAsync(filter, sort),
            Status = filter?.ToString() ?? "All",
            Sort = sort == "start" ? "start" : "submitted"
        };

        return View(model);
    }

    // GET /AdminRequests/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            return View(new AdminRequestDetailsViewModel { Request = await _requests.GetByIdAsync(id) });
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    // POST /AdminRequests/Decide/5
    [HttpPost]
    public async Task<IActionResult> Decide(int id, [Bind(Prefix = "Decision")] DecisionViewModel decision)
    {
        var outcome = decision.Outcome switch
        {
            "Accept" => RequestStatusId.Accepted,
            "Reject" => RequestStatusId.Rejected,
            _ => (RequestStatusId?)null
        };

        if (outcome is null)
            ModelState.AddModelError(string.Empty, "Choose Accept or Reject.");

        if (ModelState.IsValid)
        {
            try
            {
                var request = await _requests.DecideAsync(
                    new DecisionCommand(id, User.GetUserId(), outcome!.Value, decision.Notes));

                TempData["Success"] =
                    $"Request {request.Reference} has been {outcome.Value.ToString().ToLowerInvariant()}. " +
                    $"{request.Requester.FullName} has been notified by email.";

                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        // Show the page again with the error and the notes they typed
        var model = new AdminRequestDetailsViewModel
        {
            Request = await _requests.GetByIdAsync(id),
            Decision = decision
        };
        return View(nameof(Details), model);
    }
}