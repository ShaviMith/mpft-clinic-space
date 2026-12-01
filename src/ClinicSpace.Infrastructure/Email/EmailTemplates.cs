using System.Text;
using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using ClinicSpace.Core.Helpers;
using ClinicSpace.Core.Models;

namespace ClinicSpace.Infrastructure.Email;

public static class EmailTemplates
{
    public static EmailMessage Decision(ClinicalSpaceRequest r, string appBaseUrl)
    {
        var outcome = r.StatusId == RequestStatusId.Accepted ? "accepted" : "rejected";
        var link = $"{appBaseUrl.TrimEnd('/')}/Requests/Details/{r.Id}";

        var body = new StringBuilder()
            .AppendLine($"Dear {r.Requester.FullName},")
            .AppendLine()
            .AppendLine($"Your clinical space request {r.Reference} has been {outcome}.")
            .AppendLine()
            .AppendLine($"Location: {r.Building.Site.Region.Name} > {r.Building.Site.Name} > {r.Building.Name}")
            .AppendLine($"Start:    {UkTime.Format(r.StartUtc)}")
            .AppendLine($"End:      {UkTime.Format(r.EndUtc)}")
            .AppendLine()
            .AppendLine($"Notes from the administrator: {r.DecisionNotes ?? "None"}")
            .AppendLine()
            .AppendLine($"View your request: {link}")
            .AppendLine()
            .AppendLine("MPFT Clinic Space")
            .ToString();

        return new EmailMessage(
            To: r.Requester.Email,
            Subject: $"Clinical space request {r.Reference} {outcome}",
            Body: body);
    }
}