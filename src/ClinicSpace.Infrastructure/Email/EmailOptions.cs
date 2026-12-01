namespace ClinicSpace.Infrastructure.Email;


public class EmailOptions
{
    public string Mode { get; set; } = "Pickup";          // "Pickup" = write .eml files; "Smtp" = send to a server
    public string PickupDirectory { get; set; } = "emails";
    public string FromAddress { get; set; } = "clinicspace-noreply@example.nhs.uk";
    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 25;
    public string AppBaseUrl { get; set; } = "https://localhost:7253";
}