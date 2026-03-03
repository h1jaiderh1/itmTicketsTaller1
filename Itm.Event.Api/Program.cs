using Itm.Event.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
var events = new List<Event>
{
    new Event
    {
        Id = 1,
        Name = "Concierto ITM",
        BasePrice = 50000,
        AvailableSeats = 100
    }
};

// Obtener evento
app.MapGet("/api/events/{id:int}", (int id) =>
{
    var ev = events.FirstOrDefault(e => e.Id == id);

    if (ev == null)
        return Results.NotFound();

    return Results.Ok(ev);
});

// Reservar
app.MapPost("/api/events/reserve", (ReserveRequest request) =>
{
    var ev = events.FirstOrDefault(e => e.Id == request.EventId);

    if (ev == null)
        return Results.NotFound();

    if (ev.AvailableSeats < request.Quantity)
        return Results.BadRequest("No hay sillas suficientes");

    ev.AvailableSeats -= request.Quantity;

    return Results.Ok();
});

// Liberar
app.MapPost("/api/events/release", (ReserveRequest request) =>
{
    var ev = events.FirstOrDefault(e => e.Id == request.EventId);

    if (ev == null)
        return Results.NotFound();

    ev.AvailableSeats += request.Quantity;

    return Results.Ok();
});

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
