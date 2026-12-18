using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5001, o =>
        o.Protocols = HttpProtocols.Http1);

    options.ListenLocalhost(6001, o =>
        o.Protocols = HttpProtocols.Http2);
}); 

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddGrpc();

builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseInMemoryDatabase("UserDb"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGrpcService<UserGrpcService>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();