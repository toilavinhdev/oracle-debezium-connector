using Catalog.API;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,
    UserName = "guest",
    Password = "guest",
});

builder.Services.AddHostedService<ProductCdcConsumerService>();

var app = builder.Build();

app.MapGet("/", () => typeof(Program).Assembly.FullName);

app.Run();