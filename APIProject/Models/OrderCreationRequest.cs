using System;

namespace APIProject.Models;

public class OrderCreationRequest
{
    public required string CustomerName { get; set; }
    public required string ProductName { get; set; }
    public required int Quantity { get; set; }
}
