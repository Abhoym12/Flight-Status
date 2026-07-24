using FlightStatus.Api.Domain.Interfaces;
using FlightStatus.Api.Domain.Models;

namespace FlightStatus.Api.Services;

public class FlightAggregatorService
{
    private readonly List<IFlightStatusProvider> _providers;

    public FlightAggregatorService(IEnumerable<IFlightStatusProvider> providers)
    {
        _providers = providers.ToList();
    }

    public async Task<FlightStatusResult?> GetFlightStatusAsync(string flightNumber, DateOnly date, CancellationToken cancellationToken = default)
    {
        if (_providers.Count == 0)
        {
            return HandleUnknownResult(flightNumber, date);
        }

        var tasks = _providers.Select(provider => QueryProviderAsync(provider, flightNumber, date, cancellationToken));
        var results = await Task.WhenAll(tasks);

        var successfulResults = results
            .Where(result => result is not null)
            .Cast<FlightStatusResult>()
            .ToList();

        if (successfulResults.Count == 0)
        {
            return HandleUnknownResult(flightNumber, date);
        }

        if (successfulResults.Count == 1)
        {
            return successfulResults[0];
        }

        return successfulResults.Aggregate((currentBest, candidate) => SelectBetterResult(currentBest, candidate));
    }

    private static async Task<FlightStatusResult?> QueryProviderAsync(IFlightStatusProvider provider, string flightNumber, DateOnly date, CancellationToken cancellationToken)
    {
        try
        {
            return await provider.GetFlightStatusAsync(flightNumber, date, cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    private static FlightStatusResult SelectBetterResult(FlightStatusResult currentBest, FlightStatusResult candidate)
    {
        if (candidate.LastUpdatedUtc > currentBest.LastUpdatedUtc)
        {
            return candidate;
        }

        if (candidate.LastUpdatedUtc < currentBest.LastUpdatedUtc)
        {
            return currentBest;
        }

        if (HasMoreInformation(candidate, currentBest))
        {
            return candidate;
        }

        if (HasMoreInformation(currentBest, candidate))
        {
            return currentBest;
        }

        return currentBest;
    }

    private static bool HasMoreInformation(FlightStatusResult left, FlightStatusResult right)
    {
        var leftScore = GetInformationScore(left);
        var rightScore = GetInformationScore(right);
        return leftScore > rightScore;
    }

    private static int GetInformationScore(FlightStatusResult result)
    {
        var score = 0;

        if (result.ActualDeparture is not null)
        {
            score++;
        }

        if (result.ActualArrival is not null)
        {
            score++;
        }

        if (!string.IsNullOrWhiteSpace(result.Terminal))
        {
            score++;
        }

        if (!string.IsNullOrWhiteSpace(result.Gate))
        {
            score++;
        }

        if (!string.IsNullOrWhiteSpace(result.DelayReason))
        {
            score++;
        }

        return score;
    }

    private static FlightStatusResult HandleUnknownResult(string flightNumber, DateOnly date)
    {
        return new FlightStatusResult
        {
            FlightNumber = flightNumber,
            Date = date,
            Status = Domain.Enums.FlightStatus.Unknown,
            Message = "Unable to fetch flight information.",
            LastUpdatedUtc = DateTime.UtcNow
        };
    }
}
