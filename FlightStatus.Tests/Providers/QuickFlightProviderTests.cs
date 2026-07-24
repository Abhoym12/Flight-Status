using FakeItEasy;
using FlightStatus.Api.Domain.Enums;
using FlightStatus.Api.Providers.QuickFlight;
using Microsoft.Extensions.Configuration;
using DomainFlightStatus = FlightStatus.Api.Domain.Enums.FlightStatus;

namespace FlightStatus.Tests.Providers;

public class QuickFlightProviderTests
{
    [Fact]
    public async Task GetFlightStatusAsync_ExistingFlight_ReturnsFlightStatusResult()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["QuickFlightDataFileRelativePath"]).Returns("Providers/Data/QuickFlightData.json");
        var provider = new QuickFlightProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert
        Assert.NotNull(result);
        Assert.Equal("BA123", result!.FlightNumber);
        Assert.Equal(new DateOnly(2026, 7, 23), result.Date);
        Assert.Equal(DomainFlightStatus.OnTime, result.Status);
    }

    [Fact]
    public async Task GetFlightStatusAsync_UnknownFlight_ReturnsNull()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["QuickFlightDataFileRelativePath"]).Returns("Providers/Data/QuickFlightData.json");
        var provider = new QuickFlightProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("ZZ999", new DateOnly(2026, 7, 23));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_LowercaseFlightNumber_PerformsCaseInsensitiveLookup()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["QuickFlightDataFileRelativePath"]).Returns("Providers/Data/QuickFlightData.json");
        var provider = new QuickFlightProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("ba123", new DateOnly(2026, 7, 23));

        // Assert
        Assert.NotNull(result);
        Assert.Equal("BA123", result!.FlightNumber);
    }

    [Fact]
    public async Task GetFlightStatusAsync_WrongDate_ReturnsNull()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["QuickFlightDataFileRelativePath"]).Returns("Providers/Data/QuickFlightData.json");
        var provider = new QuickFlightProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 24));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_DelayedFlight_MapsProviderStatusAndTimes()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["QuickFlightDataFileRelativePath"]).Returns("Providers/Data/QuickFlightData.json");
        var provider = new QuickFlightProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("AI456", new DateOnly(2026, 7, 24));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(DomainFlightStatus.Delayed, result!.Status);
        Assert.Equal(new DateTime(2026, 7, 24, 14, 0, 0), result.ScheduledDeparture.ToUniversalTime());
        Assert.Equal(new DateTime(2026, 7, 24, 17, 0, 0), result.ScheduledArrival.ToUniversalTime());
        Assert.Equal(new DateTime(2026, 7, 24, 15, 15, 0), result.LastUpdatedUtc.ToUniversalTime());
    }

    [Fact]
    public async Task GetFlightStatusAsync_QuickFlightFlight_SetsUnavailableFieldsToNull()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["QuickFlightDataFileRelativePath"]).Returns("Providers/Data/QuickFlightData.json");
        var provider = new QuickFlightProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("UA999", new DateOnly(2026, 7, 27));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(DomainFlightStatus.Diverted, result!.Status);
        Assert.Null(result.ActualDeparture);
        Assert.Null(result.ActualArrival);
        Assert.Null(result.Terminal);
        Assert.Null(result.Gate);
        Assert.Null(result.DelayReason);
    }
}
