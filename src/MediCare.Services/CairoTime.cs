namespace MediCare.Services;

/// <summary>
/// Business rules use Africa/Cairo ("2 hours before", "today", working
/// hours). Stored times are UTC; convert at the boundary.
/// </summary>
public static class CairoTime
{
    public static TimeZoneInfo Zone { get; } =
        TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

    public static DateTime ToCairo(DateTime utc)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);
    }

    public static DateTime ToUtc(DateTime cairoLocal)
    {
        return TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(cairoLocal, DateTimeKind.Unspecified), Zone);
    }
}
