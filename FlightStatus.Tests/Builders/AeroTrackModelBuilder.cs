using FlightStatus.Api.Providers.AeroTrack;

namespace FlightStatus.Tests.Builders;

public class AeroTrackModelBuilder
{
    private string _flightNumber = "BA123";
    private DateOnly _flightDate = new(2026, 7, 23);
    private string _providerStatus = "ON_TIME";
    private DateTime _scheduledDeparture = new(2026, 7, 23, 8, 15, 0);
    private DateTime _scheduledArrival = new(2026, 7, 23, 10, 30, 0);
    private DateTime? _actualDeparture = new(2026, 7, 23, 8, 10, 0);
    private DateTime? _actualArrival = new(2026, 7, 23, 10, 25, 0);
    private string? _terminal = "T1";
    private string? _gate = "A12";
    private string? _delayReason = null;
    private DateTime _lastUpdatedUtc = new(2026, 7, 23, 10, 35, 0);

    public AeroTrackModelBuilder WithFlightNumber(string flightNumber)
    {
        _flightNumber = flightNumber;
        return this;
    }

    public AeroTrackModelBuilder WithFlightDate(DateOnly flightDate)
    {
        _flightDate = flightDate;
        return this;
    }

    public AeroTrackModelBuilder WithProviderStatus(string providerStatus)
    {
        _providerStatus = providerStatus;
        return this;
    }

    public AeroTrackModelBuilder WithScheduledDeparture(DateTime scheduledDeparture)
    {
        _scheduledDeparture = scheduledDeparture;
        return this;
    }

    public AeroTrackModelBuilder WithScheduledArrival(DateTime scheduledArrival)
    {
        _scheduledArrival = scheduledArrival;
        return this;
    }

    public AeroTrackModelBuilder WithActualDeparture(DateTime? actualDeparture)
    {
        _actualDeparture = actualDeparture;
        return this;
    }

    public AeroTrackModelBuilder WithActualArrival(DateTime? actualArrival)
    {
        _actualArrival = actualArrival;
        return this;
    }

    public AeroTrackModelBuilder WithTerminal(string? terminal)
    {
        _terminal = terminal;
        return this;
    }

    public AeroTrackModelBuilder WithGate(string? gate)
    {
        _gate = gate;
        return this;
    }

    public AeroTrackModelBuilder WithDelayReason(string? delayReason)
    {
        _delayReason = delayReason;
        return this;
    }

    public AeroTrackModelBuilder WithLastUpdatedUtc(DateTime lastUpdatedUtc)
    {
        _lastUpdatedUtc = lastUpdatedUtc;
        return this;
    }

    public AeroTrackFlightStatusModel Build()
    {
        return new AeroTrackFlightStatusModel
        {
            FlightNumber = _flightNumber,
            FlightDate = _flightDate,
            ProviderStatus = _providerStatus,
            ScheduledDeparture = _scheduledDeparture,
            ScheduledArrival = _scheduledArrival,
            ActualDeparture = _actualDeparture,
            ActualArrival = _actualArrival,
            Terminal = _terminal,
            Gate = _gate,
            DelayReason = _delayReason,
            LastUpdatedUtc = _lastUpdatedUtc
        };
    }
}
