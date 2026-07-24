namespace FlightStatus.Api.Providers.QuickFlight;

public class QuickFlightFlightStatusModel
{
    public required string FlightNumber { get; init; }

    public required DateOnly FlightDate { get; init; }

    public required string ProviderStatus { get; init; }

    public required DateTime ScheduledDeparture { get; init; }

    public required DateTime ScheduledArrival { get; init; }

    public required DateTime LastUpdatedUtc { get; init; }
}
