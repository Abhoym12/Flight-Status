using FlightStatus.Api.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FlightStatus.Api.Endpoints;

public static class FlightStatusEndpoint
{
    public static void MapFlightStatusEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/flights/status", async (string? flightNumber, string? date, FlightAggregatorService service) =>
        {
            if (string.IsNullOrWhiteSpace(flightNumber))
            {
                return Results.BadRequest("flightNumber is required.");
            }

            if (string.IsNullOrWhiteSpace(date))
            {
                return Results.BadRequest("date is required.");
            }

            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var parsedDate))
            {
                return Results.BadRequest("date must be in yyyy-MM-dd format.");
            }

            if (!IsValidFlightNumber(flightNumber))
            {
                return Results.BadRequest("flightNumber must be two or three uppercase letters followed by one to four digits.");
            }

            var result = await service.GetFlightStatusAsync(flightNumber, parsedDate);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetFlightStatus");
    }

    private static bool IsValidFlightNumber(string flightNumber)
    {
        if (flightNumber.Length is < 3 or > 7)
        {
            return false;
        }

        var splitIndex = flightNumber.TakeWhile(char.IsLetter).Count();

        var prefix = flightNumber[..splitIndex];
        var suffix = flightNumber[splitIndex..];

        if (prefix.Length is < 2 or > 3)
        {
            return false;
        }

        if (!prefix.All(char.IsLetter) || !prefix.All(char.IsUpper))
        {
            return false;
        }

        return suffix.All(char.IsDigit);
    }
}

