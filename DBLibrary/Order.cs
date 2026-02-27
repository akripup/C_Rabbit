using System;

namespace DBLibrary;

public class Order
{
    public required Guid Id { get; set; }
    public required string CustomerName { get; set; }
    public required string ProductName { get; set; }
    public required int Quantity { get; set; }
    public required string Status { get; set; } // Created, Reserved, Cancelled
    public DateTime CreatedAt { get; set; }
}