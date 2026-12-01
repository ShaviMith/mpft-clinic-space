using System.Net.Mail;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ClinicSpace.Infrastructure.Email;

public class SmtpEmailSender : IEmailSender
{
    private readonly EmailOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        using var mail = new MailMessage(_options.FromAddress, message.To, message.Subject, message.Body);
        using var client = new SmtpClient();

        if (_options.Mode.Equals("Smtp", StringComparison.OrdinalIgnoreCase))
        {
            client.Host = _options.SmtpHost;
            client.Port = _options.SmtpPort;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
        }
        else
        {
            
            Directory.CreateDirectory(_options.PickupDirectory);
            client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            client.PickupDirectoryLocation = _options.PickupDirectory;
        }

        await client.SendMailAsync(mail, cancellationToken);

        _logger.LogInformation("Email '{Subject}' delivered using {Mode} mode", message.Subject, _options.Mode);
    }
}