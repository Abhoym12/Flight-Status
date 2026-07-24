using FlightStatus.Api.Providers.QuickFlight;

namespace FlightStatus.Tests.Builders;

public class QuickFlightModelBuilder
{
    private string _flightNumber = "BA123";
    private DateOnly _flightDate = new(2026, 7, 23);
    private string _providerStatus = "OK";
    private DateTime _scheduledDeparture = new(2026, 7, 23, 8, 15, 0);
    private DateTime _scheduledArrival = new(2026, 7, 23, 10, 30, 0);
    private DateTime _lastUpdatedUtc = new(2026, 7, 23, 10, 30, 0);

    public QuickFlightModelBuilder WithFlightNumber(string flightNumber)
    {
        _flightNumber = flightNumber;
        return this;
    }

    public QuickFlightModelBuilder WithFlightDate(DateOnly flightDate)
    {
        _flightDate = flightDate;
        return this;
    }

    public QuickFlightModelBuilder WithProviderStatus(string providerStatus)
    {
        _providerStatus = providerStatus;
        return this;
    }

    public QuickFlightModelBuilder WithScheduledDeparture(DateTime scheduledDeparture)
    {
        _scheduledDeparture = scheduledDeparture;
        return this;
    }

    public QuickFlightModelBuilder WithScheduledArrival(DateTime scheduledArrival)
    {
        _scheduledArrival = scheduledArrival;
        return this;
    }

    public QuickFlightModelBuilder WithLastUpdatedUtc(DateTime lastUpdatedUtc)
    {
        _lastUpdatedUtc = lastUpdatedUtc;
        return this;
    }

    public QuickFlightFlightStatusModel Build()
    {
        return new QuickFlightFlightStatusModel
        {
            FlightNumber = _flightNumber,
            FlightDate = _flightDate,
            ProviderStatus = _providerStatus,
            ScheduledDeparture = _scheduledDeparture,
            ScheduledArrival = _scheduledArrival,
            LastUpdatedUtc = _lastUpdatedUtc
        };
    }
}
