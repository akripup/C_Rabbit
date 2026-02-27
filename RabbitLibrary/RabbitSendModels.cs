using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using DBLibrary;

namespace RabbitLibrary
{
    public class RabbitMqServiceSender
    {
        public static async Task SendMessage(string queue_name, string message)
        {
            var factory = new ConnectionFactory() { HostName = "192.168.0.101", Port = 5672 };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();
            {
                await channel.QueueDeclareAsync(queue: queue_name, durable: false, exclusive: false, autoDelete: false, arguments: null);

                var body = Encoding.UTF8.GetBytes(message);

                await channel.BasicPublishAsync(exchange: string.Empty, routingKey: queue_name, body: body);
            }
        }
        public static async Task SendNotification(Order orderNotification)
        {
            var factory = new ConnectionFactory() { HostName = "192.168.0.101", Port = 5672 };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();
            {
                await channel.ExchangeDeclareAsync(
                exchange: "notification_exchange",
                type: "direct",
                durable: false,
                autoDelete: false,
                arguments: null
            );

                await channel.QueueDeclareAsync(queue: "", durable: false, exclusive: false, autoDelete: false, arguments: null);
                string json = JsonSerializer.Serialize(orderNotification);
                var body = Encoding.UTF8.GetBytes(json);

                await channel.BasicPublishAsync(exchange: "notification_exchange", routingKey: "notification", body: body);
            }
        }
    }
}
