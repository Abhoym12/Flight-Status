using FakeItEasy;
using FlightStatus.Api.Providers.AeroTrack;
using Microsoft.Extensions.Configuration;
using DomainFlightStatus = FlightStatus.Api.Domain.Enums.FlightStatus;

namespace FlightStatus.Tests.Providers;

public class AeroTrackProviderTests
{
    [Fact]
    public async Task GetFlightStatusAsync_ExistingFlight_ReturnsFlightStatusResult()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["AeroTrackDataFileRelativePath"]).Returns("Providers/Data/AeroTrackData.json");
        var provider = new AeroTrackProvider(configuration);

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
        A.CallTo(() => configuration["AeroTrackDataFileRelativePath"]).Returns("Providers/Data/AeroTrackData.json");
        var provider = new AeroTrackProvider(configuration);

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
        A.CallTo(() => configuration["AeroTrackDataFileRelativePath"]).Returns("Providers/Data/AeroTrackData.json");
        var provider = new AeroTrackProvider(configuration);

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
        A.CallTo(() => configuration["AeroTrackDataFileRelativePath"]).Returns("Providers/Data/AeroTrackData.json");
        var provider = new AeroTrackProvider(configuration);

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
        A.CallTo(() => configuration["AeroTrackDataFileRelativePath"]).Returns("Providers/Data/AeroTrackData.json");
        var provider = new AeroTrackProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("AI456", new DateOnly(2026, 7, 24));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(DomainFlightStatus.Delayed, result!.Status);
        Assert.Equal(new DateTime(2026, 7, 24, 14, 0, 0), result.ScheduledDeparture.ToUniversalTime());
        Assert.Equal(new DateTime(2026, 7, 24, 17, 0, 0), result.ScheduledArrival.ToUniversalTime());
        Assert.Equal(new DateTime(2026, 7, 24, 15, 0, 0), result.LastUpdatedUtc.ToUniversalTime());
    }

    [Fact]
    public async Task GetFlightStatusAsync_RichProviderFlight_MapsOptionalFields()
    {
        // Arrange
        var configuration = A.Fake<IConfiguration>();
        A.CallTo(() => configuration["AeroTrackDataFileRelativePath"]).Returns("Providers/Data/AeroTrackData.json");
        var provider = new AeroTrackProvider(configuration);

        // Act
        var result = await provider.GetFlightStatusAsync("AA1001", new DateOnly(2026, 7, 25));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(DomainFlightStatus.Cancelled, result!.Status);
        Assert.Equal(new DateTime(2026, 7, 25, 6, 30, 0), result.ScheduledDeparture.ToUniversalTime());
        Assert.Equal(new DateTime(2026, 7, 25, 9, 0, 0), result.ScheduledArrival.ToUniversalTime());
        Assert.Equal(new DateTime(2026, 7, 25, 6, 35, 0), result.LastUpdatedUtc.ToUniversalTime());
        Assert.Null(result.ActualDeparture);
        Assert.Null(result.ActualArrival);
        Assert.Equal("T3", result.Terminal);
        Assert.Equal("C4", result.Gate);
        Assert.Equal("Operational", result.DelayReason);
    }
}
