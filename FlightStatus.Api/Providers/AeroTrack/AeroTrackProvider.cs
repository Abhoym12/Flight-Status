using System.Text.Json;
using FlightStatus.Api.Domain.Interfaces;
using FlightStatus.Api.Domain.Models;

namespace FlightStatus.Api.Providers.AeroTrack;

public class AeroTrackProvider : IFlightStatusProvider
{
    private readonly List<AeroTrackFlightStatusModel> _flights;
    private static IConfiguration _configuration;

    public AeroTrackProvider(IConfiguration configuration)
    {
        _configuration = configuration;
        _flights = LoadFlights();
    }

    public async Task<FlightStatusResult?> GetFlightStatusAsync(string flightNumber, DateOnly date, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;

        var flight = _flights.FirstOrDefault(item =>
            string.Equals(item.FlightNumber, flightNumber, StringComparison.OrdinalIgnoreCase) &&
            item.FlightDate == date);

        return flight is null ? null : MapToResult(flight);
    }

    private static FlightStatusResult MapToResult(AeroTrackFlightStatusModel flight)
    {
        return new FlightStatusResult
        {
            FlightNumber = flight.FlightNumber,
            Date = flight.FlightDate,
            Status = MapStatus(flight.ProviderStatus),
            ScheduledDeparture = flight.ScheduledDeparture,
            ScheduledArrival = flight.ScheduledArrival,
            ActualDeparture = flight.ActualDeparture,
            ActualArrival = flight.ActualArrival,
            Terminal = flight.Terminal,
            Gate = flight.Gate,
            DelayReason = flight.DelayReason,
            LastUpdatedUtc = flight.LastUpdatedUtc,
            Message = null
        };
    }

    private static FlightStatus.Api.Domain.Enums.FlightStatus MapStatus(string providerStatus)
    {
        return providerStatus.Trim().ToUpperInvariant() switch
        {
            "ON_TIME" => Domain.Enums.FlightStatus.OnTime,
            "DELAYED" => Domain.Enums.FlightStatus.Delayed,
            "CANCELLED" => Domain.Enums.FlightStatus.Cancelled,
            "DIVERTED" => Domain.Enums.FlightStatus.Diverted,
            _ => throw new InvalidOperationException($"Unsupported AeroTrack status '{providerStatus}'.")
        };
    }

    private List<AeroTrackFlightStatusModel> LoadFlights()
    {
        var assemblyDirectory = AppContext.BaseDirectory;
        var filePath = Path.Combine(assemblyDirectory, _configuration["AeroTrackDataFileRelativePath"]!);
        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<AeroTrackFlightStatusModel>>(json) ?? new List<AeroTrackFlightStatusModel>();
    }
}
