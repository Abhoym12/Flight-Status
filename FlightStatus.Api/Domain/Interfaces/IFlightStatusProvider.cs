using FlightStatus.Api.Domain.Models;

namespace FlightStatus.Api.Domain.Interfaces;

public interface IFlightStatusProvider
{
    Task<FlightStatusResult?> GetFlightStatusAsync(string flightNumber, DateOnly date, CancellationToken cancellationToken = default);
}
