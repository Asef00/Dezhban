using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Mission.Infrastructure.Persistence;
using RabbitMQ.Client;

namespace Mission.Infrastructure.Messaging;

public sealed class RabbitMqOutboxPublisher(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<RabbitMqOutboxPublisher> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<MissionDbContext>();
                var messages = await db.OutboxMessages.Where(x => x.ProcessedAt == null).OrderBy(x => x.OccurredAt).Take(20).ToListAsync(stoppingToken);
                if (messages.Count == 0) { await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken); continue; }

                var factory = new ConnectionFactory { Uri = new Uri(configuration["RabbitMq:Uri"] ?? "amqp://guest:guest@localhost:5672/") };
                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();
                channel.ExchangeDeclare("dezhban.events", ExchangeType.Topic, durable: true);
                foreach (var message in messages)
                {
                    var routingKey = message.Type;
                    var body = Encoding.UTF8.GetBytes(message.Payload);
                    channel.BasicPublish("dezhban.events", routingKey, basicProperties: null, body: body);
                    message.ProcessedAt = DateTimeOffset.UtcNow;
                    message.Error = null;
                }
                await db.SaveChangesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Outbox publishing failed; messages will be retried.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
