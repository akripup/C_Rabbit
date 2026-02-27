using DBLibrary;
using Microsoft.EntityFrameworkCore;
public partial class Program
{
    private static void Main(string[] args)
    {


        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<ApplicationContext>();
        // Добавьте в начало файла
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
            });
        });


        var app = builder.Build();
        app.UseCors("AllowAll");

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();



        app.MapPost("/api/orders", static async (
            APIProject.Models.OrderCreationRequest request
            // ApplicationContext dbContext
            // ,APIProject.Services.RabbitMQService classname
            ) =>
        {
            // Создаем новый заказ
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerName = request.CustomerName,
                ProductName = request.ProductName,
                Quantity = request.Quantity,
                Status = "Created",
                CreatedAt = DateTime.UtcNow
            };
            // Сохраняем в базу данных
            using (ApplicationContext dbContext = new())
            {
                dbContext.Orders.Add(order);
                await dbContext.SaveChangesAsync();
            }

            await RabbitLibrary.RabbitMqServiceSender.SendMessage("order.created.queue", order.Id.ToString());

            return Results.Created($"/api/orders/{order.Id}", order);
        })
        .WithName("CreateOrder")
        .Produces<Order>(StatusCodes.Status201Created)
        .ProducesValidationProblem();

        app.Run();
    }
}