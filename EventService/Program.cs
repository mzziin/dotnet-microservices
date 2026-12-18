using EventService.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using EventService.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5002, o =>
        o.Protocols = HttpProtocols.Http1);

    options.ListenLocalhost(6002, o =>
        o.Protocols = HttpProtocols.Http2);
});

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddGrpc();

builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseInMemoryDatabase("EventDb"));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGrpcService<EventGrpcService>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();