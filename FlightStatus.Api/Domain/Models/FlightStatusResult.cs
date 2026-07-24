namespace FlightStatus.Api.Domain.Models;

using FlightStatus.Api.Domain.Enums;

public class FlightStatusResult
{
    public string FlightNumber { get; set; }

    public DateOnly Date { get; set; }

    public FlightStatus Status { get; set; }

    public DateTime ScheduledDeparture { get; set; }

    public DateTime ScheduledArrival { get; set; }

    public DateTime? ActualDeparture { get; set; }

    public DateTime? ActualArrival { get; set; }

    public string? Terminal { get; set; }

    public string? Gate { get; set; }

    public string? DelayReason { get; set; }

    public DateTime LastUpdatedUtc { get; set; }

    public string? Message { get; set; }
}
