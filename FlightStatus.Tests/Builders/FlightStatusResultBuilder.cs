using FlightStatus.Api.Domain.Models;

namespace FlightStatus.Tests.Builders;

public class FlightStatusResultBuilder
{
    private string _flightNumber = "BA123";
    private DateOnly _date = new(2026, 7, 23);
    private Api.Domain.Enums.FlightStatus _status = Api.Domain.Enums.FlightStatus.OnTime;
    private DateTime _scheduledDeparture = new(2026, 7, 23, 8, 15, 0);
    private DateTime _scheduledArrival = new(2026, 7, 23, 10, 30, 0);
    private DateTime? _actualDeparture = new(2026, 7, 23, 8, 10, 0);
    private DateTime? _actualArrival = new(2026, 7, 23, 10, 25, 0);
    private string? _terminal = "T1";
    private string? _gate = "A12";
    private string? _delayReason = null;
    private DateTime _lastUpdatedUtc = new(2026, 7, 23, 10, 35, 0);
    private string? _message = null;

    public FlightStatusResultBuilder WithFlightNumber(string flightNumber)
    {
        _flightNumber = flightNumber;
        return this;
    }

    public FlightStatusResultBuilder WithFlightDate(DateOnly date)
    {
        _date = date;
        return this;
    }

    public FlightStatusResultBuilder WithStatus(FlightStatus.Api.Domain.Enums.FlightStatus status)
    {
        _status = status;
        return this;
    }

    public FlightStatusResultBuilder WithScheduledDeparture(DateTime scheduledDeparture)
    {
        _scheduledDeparture = scheduledDeparture;
        return this;
    }

    public FlightStatusResultBuilder WithScheduledArrival(DateTime scheduledArrival)
    {
        _scheduledArrival = scheduledArrival;
        return this;
    }

    public FlightStatusResultBuilder WithActualDeparture(DateTime? actualDeparture)
    {
        _actualDeparture = actualDeparture;
        return this;
    }

    public FlightStatusResultBuilder WithActualArrival(DateTime? actualArrival)
    {
        _actualArrival = actualArrival;
        return this;
    }

    public FlightStatusResultBuilder WithTerminal(string? terminal)
    {
        _terminal = terminal;
        return this;
    }

    public FlightStatusResultBuilder WithGate(string? gate)
    {
        _gate = gate;
        return this;
    }

    public FlightStatusResultBuilder WithDelayReason(string? delayReason)
    {
        _delayReason = delayReason;
        return this;
    }

    public FlightStatusResultBuilder WithLastUpdatedUtc(DateTime lastUpdatedUtc)
    {
        _lastUpdatedUtc = lastUpdatedUtc;
        return this;
    }

    public FlightStatusResultBuilder WithMessage(string? message)
    {
        _message = message;
        return this;
    }

    public FlightStatusResult Build()
    {
        return new FlightStatusResult
        {
            FlightNumber = _flightNumber,
            Date = _date,
            Status = _status,
            ScheduledDeparture = _scheduledDeparture,
            ScheduledArrival = _scheduledArrival,
            ActualDeparture = _actualDeparture,
            ActualArrival = _actualArrival,
            Terminal = _terminal,
            Gate = _gate,
            DelayReason = _delayReason,
            LastUpdatedUtc = _lastUpdatedUtc,
            Message = _message
        };
    }
}
