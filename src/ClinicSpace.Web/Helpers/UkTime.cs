namespace ClinicSpace.Web.Helpers;

// Users enter and see UK time; the database stores UTC
public static class UkTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    public static DateTime ToUtc(DateTime ukLocal) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(ukLocal, DateTimeKind.Unspecified), Zone);

    // e.g. 01:30 on the morning the clocks go forward doesn't exist
    public static bool IsValid(DateTime ukLocal) =>
        !Zone.IsInvalidTime(DateTime.SpecifyKind(ukLocal, DateTimeKind.Unspecified));

    public static string Format(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone)
            .ToString("dd/MM/yyyy HH:mm");
}