using ClinicSpace.Core.Models;

namespace ClinicSpace.Core.Interfaces;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}