using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using DBLibrary;
using RabbitLibrary;

namespace InventoryService
{
    internal class Program
    {
        public static async Task Main()
        {
            var factory = new ConnectionFactory { HostName = "192.168.0.101", Port = 5672 };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "order.created.queue", durable: false, exclusive: false, autoDelete: false,
                arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($" Received message: {message}");
                // saving Created or Cancelled status for order and returning order object
                Order order = await CheckOrderExistence(message);
                await CheckOrderPossibility(order);
                await RabbitMqServiceSender.SendNotification(order);
            };

            await channel.BasicConsumeAsync("order.created.queue", autoAck: true, consumer: consumer);

            Console.WriteLine(" Press [enter] to exit.");
            Console.ReadLine();
        }

        private static async Task<Order> CheckOrderExistence(string message)
        {
            Guid order_guid = Guid.Parse(message);
            Console.WriteLine(message);
            using (ApplicationContext dbContext = new())
            {
                // 1. find and return record
                var item = dbContext.Orders.FirstOrDefault(u => u.Id.Equals(order_guid));
                return item;
            }
        }
            
        private static async Task CheckOrderPossibility(Order item)
        {
            using (ApplicationContext dbContext = new())
            {
                if (item != null)
                {
                    // 2. Меняем значение
                    item.Status = RandomStatus();

                    // 3. Сохраняем изменения
                    await dbContext.SaveChangesAsync();
                }
            }
            
        }
        private static string RandomStatus()
        {
            // 1. Инициализация списка
            List<string> status_list = new() { "Reserved", "Cancelled" };

            // 2. Создание экземпляра Random
            Random rnd = new();

            // 3. Получение случайного индекса
            int randomIndex = rnd.Next(0, status_list.Count);

            // 4. Получение объекта
            string random_status = status_list[randomIndex];
            return random_status;
        }
        
    }
}
