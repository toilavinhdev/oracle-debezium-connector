using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Catalog.API;

public class ProductCdcConsumerService(ConnectionFactory connectionFactory, IServiceProvider serviceProvider)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var scope = serviceProvider.CreateAsyncScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ProductCdcConsumerService>>();
        
        var connection = await connectionFactory.CreateConnectionAsync(stoppingToken);
        var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.ExchangeDeclareAsync(
            exchange: "ecommerce.debezium.ECOMMERCE_USER.PRODUCT",
            type: ExchangeType.Fanout,
            durable: false,
            cancellationToken: stoppingToken);

        var queue = await channel.QueueDeclareAsync(
            queue: "product-cdc-queue",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                { "x-queue-type", "quorum" },
                { "x-message-ttl", 360000 }
            },
            cancellationToken: stoppingToken);

        await channel.QueueBindAsync(
            queue: queue.QueueName,
            exchange: "ecommerce.debezium.ECOMMERCE_USER.PRODUCT",
            routingKey: string.Empty,
            cancellationToken: stoppingToken);
        
        var consumer = new AsyncEventingBasicConsumer(channel);
        
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            logger.LogInformation("{Prefix}: {@Payload}", nameof(ProductCdcConsumerService), json);
            await Task.CompletedTask;
        };

        await channel.BasicConsumeAsync(
            queue: queue.QueueName, 
            autoAck: true,
            consumer: consumer,
            cancellationToken: stoppingToken);
    }
}