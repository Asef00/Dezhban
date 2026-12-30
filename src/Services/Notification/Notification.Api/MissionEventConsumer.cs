using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Notification.Api;

public sealed class MissionEventConsumer(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<MissionEventConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory { Uri = new Uri(configuration["RabbitMq:Uri"] ?? "amqp://guest:guest@localhost:5672/") };
                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();
                channel.ExchangeDeclare("dezhban.events", ExchangeType.Topic, durable: true);
                channel.QueueDeclare("notifications.mission-events", durable: true, exclusive: false, autoDelete: false);
                channel.QueueBind("notifications.mission-events", "dezhban.events", "Mission*");
                channel.BasicQos(0, 10, false);
                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += async (_, args) =>
                {
                    try
                    {
                        var notification = MissionNotificationFactory.FromJson(args.RoutingKey, Encoding.UTF8.GetString(args.Body.ToArray()));
                        await using var scope = scopeFactory.CreateAsyncScope();
                        var db = scope.ServiceProvider.GetRequiredService<NotificationDb>();
                        if (!await db.Notifications.AnyAsync(x => x.EventId == notification.EventId, stoppingToken))
                        {
                            notification.ReceivedAt = DateTimeOffset.UtcNow;
                            db.Notifications.Add(notification);
                            await db.SaveChangesAsync(stoppingToken);
                        }
                        channel.BasicAck(args.DeliveryTag, false);
                    }
                    catch (Exception exception) { logger.LogError(exception, "Could not process mission event"); channel.BasicNack(args.DeliveryTag, false, true); }
                };
                channel.BasicConsume("notifications.mission-events", autoAck: false, consumer);
                while (!stoppingToken.IsCancellationRequested && connection.IsOpen) await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
            catch (Exception exception) { logger.LogWarning(exception, "RabbitMQ consumer unavailable; reconnecting."); await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); }
        }
    }
}

public static class MissionNotificationFactory
{
    public static NotificationRecord FromJson(string eventType, string payload)
    {
        using var json = JsonDocument.Parse(payload);
        var root = json.RootElement;
        var title = root.TryGetProperty("title", out var titleElement) ? titleElement.GetString() : null;
        var status = root.TryGetProperty("status", out var statusElement) ? statusElement.GetString() : null;
        var message = eventType switch
        {
            "MissionCreatedV1" => $"Mission created: {title}",
            "MissionUpdatedV1" => $"Mission updated: {title}",
            "MissionStatusChangedV1" => $"Mission status changed to {status}",
            _ => "Mission event received."
        };
        return new NotificationRecord
        {
            Id = Guid.NewGuid(), EventId = root.GetProperty("eventId").GetGuid(),
            MissionId = root.GetProperty("missionId").GetGuid(), EventType = eventType,
            Message = message, OccurredAt = root.GetProperty("occurredAt").GetDateTimeOffset()
        };
    }
}
