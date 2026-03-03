using Itm.Discount.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var discounts = new List<Discount>
{
    new Discount
    {
        Code = "ITM50",
        Percentage = 0.5m
    }
};

app.MapGet("/api/discounts/{code}", (string code) =>
{
    var discount = discounts
        .FirstOrDefault(d => d.Code == code);

    if (discount == null)
        return Results.NotFound();

    return Results.Ok(discount);
});


app.Run();


