using BookingService.Data;
using Microsoft.EntityFrameworkCore;
using Contracts.Users;
using Contracts.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

//database
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseInMemoryDatabase("BookingDb"));

builder.Services.AddGrpcClient<UserRpc.UserRpcClient>(options =>
{
    options.Address = new Uri(
        builder.Configuration["Services:UserService:BaseUrl"]!
    );
});

builder.Services.AddGrpcClient<EventRpc.EventRpcClient>(options =>
{
    options.Address = new Uri(
        builder.Configuration["Services:EventService:BaseUrl"]!
    );
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();