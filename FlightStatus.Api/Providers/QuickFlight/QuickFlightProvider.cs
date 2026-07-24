using System.Text.Json;
using FlightStatus.Api.Domain.Enums;
using FlightStatus.Api.Domain.Interfaces;
using FlightStatus.Api.Domain.Models;

namespace FlightStatus.Api.Providers.QuickFlight;

public class QuickFlightProvider : IFlightStatusProvider
{
    private readonly List<QuickFlightFlightStatusModel> _flights;
    private static IConfiguration _configuration;

    public QuickFlightProvider(IConfiguration configuration)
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

    private static FlightStatusResult MapToResult(QuickFlightFlightStatusModel flight)
    {
        return new FlightStatusResult
        {
            FlightNumber = flight.FlightNumber,
            Date = flight.FlightDate,
            Status = MapStatus(flight.ProviderStatus),
            ScheduledDeparture = flight.ScheduledDeparture,
            ScheduledArrival = flight.ScheduledArrival,
            ActualDeparture = null,
            ActualArrival = null,
            Terminal = null,
            Gate = null,
            DelayReason = null,
            LastUpdatedUtc = flight.LastUpdatedUtc,
            Message = null
        };
    }

    private static Domain.Enums.FlightStatus MapStatus(string providerStatus)
    {
        return providerStatus.Trim().ToUpperInvariant() switch
        {
            "OK" => Domain.Enums.FlightStatus.OnTime,
            "DELAYED" => Domain.Enums.FlightStatus.Delayed,
            "CANCELLED" => Domain.Enums.FlightStatus.Cancelled,
            "DIVERTED" => Domain.Enums.FlightStatus.Diverted,
            _ => throw new InvalidOperationException($"Unsupported QuickFlight status '{providerStatus}'.")
        };
    }

    private List<QuickFlightFlightStatusModel> LoadFlights()
    {
        var assemblyDirectory = AppContext.BaseDirectory;
        var filePath = Path.Combine(assemblyDirectory, _configuration["QuickFlightDataFileRelativePath"]!);
        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<QuickFlightFlightStatusModel>>(json) ?? new List<QuickFlightFlightStatusModel>();
    }
}
