using BookingService.Data;
using Microsoft.EntityFrameworkCore;
using BookingService.Clients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

//database
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseInMemoryDatabase("BookingDb"));

builder.Services.AddHttpClient("UserService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:UserService:BaseUrl"]!);

    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddHttpClient("EventService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:EventService:BaseUrl"]!);

    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();