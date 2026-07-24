namespace FlightStatus.Api.Providers.AeroTrack;

public class AeroTrackFlightStatusModel
{
    public string FlightNumber { get; init; }

    public DateOnly FlightDate { get; init; }

    public string ProviderStatus { get; init; }

    public DateTime ScheduledDeparture { get; init; }

    public DateTime ScheduledArrival { get; init; }

    public DateTime? ActualDeparture { get; init; }

    public DateTime? ActualArrival { get; init; }

    public string? Terminal { get; init; }

    public string? Gate { get; init; }

    public string? DelayReason { get; init; }

    public DateTime LastUpdatedUtc { get; init; }
}
