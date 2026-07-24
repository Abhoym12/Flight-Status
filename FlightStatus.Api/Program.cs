using FlightStatus.Api.Endpoints;
using FlightStatus.Api.Domain.Interfaces;
using FlightStatus.Api.Providers.AeroTrack;
using FlightStatus.Api.Providers.QuickFlight;
using FlightStatus.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IFlightStatusProvider, AeroTrackProvider>();
builder.Services.AddTransient<IFlightStatusProvider, QuickFlightProvider>();
builder.Services.AddTransient<FlightAggregatorService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("An unexpected error occurred.");
    });
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapFlightStatusEndpoints();

app.Run();
