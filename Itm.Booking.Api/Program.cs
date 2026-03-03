using Itm.Booking.Api.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddHttpClient("EventClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7135");
})
.AddStandardResilienceHandler();

builder.Services.AddHttpClient("DiscountClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7130");
})
.AddStandardResilienceHandler();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/api/bookings", async (
    BookingRequest request,
    IHttpClientFactory factory) =>
{
    var eventClient = factory.CreateClient("EventClient");
    var discountClient = factory.CreateClient("DiscountClient");

    EventDto eventData;
    DiscountDto discountData = null;

    // Paralelo
    try
    {
        var eventTask =
            eventClient.GetFromJsonAsync<EventDto>(
                $"/api/events/{request.EventId}");

        var discountTask =
            discountClient.GetFromJsonAsync<DiscountDto>(
                $"/api/discounts/{request.DiscountCode}");

        await Task.WhenAll(eventTask, discountTask);

        eventData = await eventTask;
        discountData = await discountTask;
    }
    catch
    {
        return Results.BadRequest("Evento o descuento inválido");
    }

    var subtotal = eventData.BasePrice * request.Tickets;

    var discount = discountData != null
        ? subtotal * discountData.Percentage
        : 0;

    var total = subtotal - discount;

    // Reservar
    var reserveResponse =
        await eventClient.PostAsJsonAsync(
            "/api/events/reserve",
            new
            {
                EventId = request.EventId,
                Quantity = request.Tickets
            });

    if (!reserveResponse.IsSuccessStatusCode)
        return Results.BadRequest("No hay cupos");

    try
    {
        bool paymentSuccess =
            new Random().Next(1, 10) > 5;

        if (!paymentSuccess)
            throw new Exception();

        return Results.Ok(new
        {
            Status = "Exitoso",
            Total = total,
            Message = "Compra realizada"
        });
    }
    catch
    {
        // Compensar
        await eventClient.PostAsJsonAsync(
            "/api/events/release",
            new
            {
                EventId = request.EventId,
                Quantity = request.Tickets
            });

        return Results.Problem(
            "Pago fallido, sillas liberadas");
    }
});

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
