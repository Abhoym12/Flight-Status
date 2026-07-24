using FakeItEasy;
using FlightStatus.Api.Domain.Interfaces;
using FlightStatus.Api.Domain.Models;
using FlightStatus.Api.Services;
using FlightStatus.Tests.Builders;

namespace FlightStatus.Tests.Services;

public class FlightAggregatorServiceTests
{
    [Fact]
    public async Task GetFlightStatusAsync_AllProvidersReturnNull_ReturnsUnknownResult()
    {
        // Arrange

        var firstProvider = CreateProvider(null);
        var secondProvider = CreateProvider(null);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.NotNull(result);
        Assert.Equal("BA123", result!.FlightNumber);
        Assert.Equal(new DateOnly(2026, 7, 23), result.Date);
        Assert.Equal(Api.Domain.Enums.FlightStatus.Unknown, result.Status);
        Assert.Equal("Unable to fetch flight information.", result.Message);

    }

    [Fact]
    public async Task GetFlightStatusAsync_EmptyProviderCollection_ReturnsUnknownResult()
    {
        // Arrange

        var service = new FlightAggregatorService(Array.Empty<IFlightStatusProvider>());

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.NotNull(result);
        Assert.Equal("BA123", result!.FlightNumber);
        Assert.Equal(new DateOnly(2026, 7, 23), result.Date);
        Assert.Equal(Api.Domain.Enums.FlightStatus.Unknown, result.Status);
        Assert.Equal("Unable to fetch flight information.", result.Message);
    }

    [Fact]
    public async Task GetFlightStatusAsync_SingleProviderReturnsData_ReturnsProviderResult()
    {
        // Arrange

        var expectedResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var provider = CreateProvider(expectedResult);
        var service = new FlightAggregatorService(new[] { provider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(expectedResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_MultipleProviders_ReturnsNewestResult()
    {
        // Arrange

        var olderResult = CreateResult(new DateTime(2026, 7, 23, 10, 30, 0));
        var newerResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var firstProvider = CreateProvider(olderResult);
        var secondProvider = CreateProvider(newerResult);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(newerResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_OlderProviderResultIgnored_ReturnsNewestResult()
    {
        // Arrange

        var olderResult = CreateResult(new DateTime(2026, 7, 23, 10, 30, 0));
        var newerResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var firstProvider = CreateProvider(newerResult);
        var secondProvider = CreateProvider(olderResult);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(newerResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_EqualTimestampsAndMoreInformation_WinsRicherResult()
    {
        // Arrange

        var lessRichResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0), terminal: null, gate: null);
        var richerResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0), terminal: "T1", gate: "A12", actualDeparture: new DateTime(2026, 7, 23, 8, 10, 0));
        var firstProvider = CreateProvider(lessRichResult);
        var secondProvider = CreateProvider(richerResult);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(richerResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_EqualTimestampsAndEqualRichness_UsesFirstProvider()
    {
        // Arrange

        var firstResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0), terminal: "T1", gate: "A12");
        var secondResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0), terminal: "T1", gate: "A12");
        var firstProvider = CreateProvider(firstResult);
        var secondProvider = CreateProvider(secondResult);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(firstResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_NullProviderResponsesIgnored_ReturnsValidResult()
    {
        // Arrange

        var validResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var firstProvider = CreateProvider(null);
        var secondProvider = CreateProvider(validResult);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(validResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_MixtureOfNullAndValidResponses_ReturnsValidResult()
    {
        // Arrange

        var validResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var firstProvider = CreateProvider(validResult);
        var secondProvider = CreateProvider(null);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(validResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_OneProviderThrowsAndAnotherSucceeds_ReturnsSuccessfulResult()
    {
        // Arrange

        var successfulResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var throwingProvider = CreateThrowingProvider(new InvalidOperationException("boom"));
        var successfulProvider = CreateProvider(successfulResult);
        var service = new FlightAggregatorService(new[] { throwingProvider, successfulProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.Same(successfulResult, result);
    }

    [Fact]
    public async Task GetFlightStatusAsync_MultipleProvidersThrow_ReturnsUnknownResult()
    {
        // Arrange

        var firstProvider = CreateThrowingProvider(new InvalidOperationException("boom"));
        var secondProvider = CreateThrowingProvider(new InvalidOperationException("boom"));
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.NotNull(result);
        Assert.Equal("BA123", result!.FlightNumber);
        Assert.Equal(new DateOnly(2026, 7, 23), result.Date);
        Assert.Equal(Api.Domain.Enums.FlightStatus.Unknown, result.Status);
        Assert.Equal("Unable to fetch flight information.", result.Message);
    }

    [Fact]
    public async Task GetFlightStatusAsync_AllProvidersThrow_ReturnsUnknownResult()
    {
        // Arrange

        var firstProvider = CreateThrowingProvider(new InvalidOperationException("boom"));
        var secondProvider = CreateThrowingProvider(new InvalidOperationException("boom"));
        var thirdProvider = CreateThrowingProvider(new InvalidOperationException("boom"));
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider, thirdProvider });

        // Act

        var result = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.NotNull(result);
        Assert.Equal("BA123", result!.FlightNumber);
        Assert.Equal(new DateOnly(2026, 7, 23), result.Date);
        Assert.Equal(Api.Domain.Enums.FlightStatus.Unknown, result.Status);
        Assert.Equal("Unable to fetch flight information.", result.Message);
    }

    [Fact]
    public async Task GetFlightStatusAsync_RepeatedExecutionWithSameResponses_ReturnsSameOutcome()
    {
        // Arrange

        var expectedResult = CreateResult(new DateTime(2026, 7, 23, 10, 35, 0));
        var firstProvider = CreateProvider(expectedResult);
        var secondProvider = CreateProvider(expectedResult);
        var service = new FlightAggregatorService(new[] { firstProvider, secondProvider });

        // Act

        var firstExecution = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));
        var secondExecution = await service.GetFlightStatusAsync("BA123", new DateOnly(2026, 7, 23));

        // Assert

        Assert.NotNull(firstExecution);
        Assert.NotNull(secondExecution);
        Assert.Equal(firstExecution!.FlightNumber, secondExecution!.FlightNumber);
        Assert.Equal(firstExecution.LastUpdatedUtc, secondExecution.LastUpdatedUtc);
        Assert.Equal(firstExecution.Status, secondExecution.Status);
    }

    private static IFlightStatusProvider CreateProvider(FlightStatusResult? result)
    {
        var provider = A.Fake<IFlightStatusProvider>();

        A.CallTo(() => provider.GetFlightStatusAsync(A<string>._, A<DateOnly>._, A<CancellationToken>._))
            .Returns(Task.FromResult(result));

        return provider;
    }

    private static IFlightStatusProvider CreateThrowingProvider(Exception exception)
    {
        var provider = A.Fake<IFlightStatusProvider>();

        A.CallTo(() => provider.GetFlightStatusAsync(A<string>._, A<DateOnly>._, A<CancellationToken>._))
            .ThrowsAsync(exception);

        return provider;
    }

    private static FlightStatusResult CreateResult(DateTime lastUpdatedUtc, string? terminal = null, string? gate = null, DateTime? actualDeparture = null, DateTime? actualArrival = null)
    {
        return new FlightStatusResultBuilder()
            .WithLastUpdatedUtc(lastUpdatedUtc)
            .WithTerminal(terminal)
            .WithGate(gate)
            .WithActualDeparture(actualDeparture)
            .WithActualArrival(actualArrival)
            .Build();
    }
}
