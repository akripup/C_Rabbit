using DBLibrary;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;


namespace NotificationService
{
    internal class Program
    {
        public static async Task Main()
        {
            var factory = new ConnectionFactory { HostName = "192.168.0.101", Port = 5672 };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "", durable: false, exclusive: false, autoDelete: false,
                arguments: null);
            {
                await channel.ExchangeDeclareAsync(
                exchange: "notification_exchange",
                type: "direct",
                durable: false,
                autoDelete: false,
                arguments: null);
            };
            await channel.QueueBindAsync(
                queue: "", // Используем сгенерированное имя
                exchange: "notification_exchange",
                routingKey: "notification"
            );

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                Console.WriteLine($" Received message: {json}");

                var order = JsonSerializer.Deserialize<Order>(json);
                var notification = new Notification
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    Status = order.Status,
                    CreatedAt = DateTime.UtcNow
                };
                using (ApplicationContext dbContext = new())
                {
                    dbContext.Notifications.Add(notification);
                    await dbContext.SaveChangesAsync();
                }
                // реально добавить в бд
                Console.WriteLine($" log added to db");
            };

            await channel.BasicConsumeAsync("", autoAck: true, consumer: consumer);

            Console.WriteLine(" Press [enter] to exit.");
            Console.ReadLine();
        }

    }
}