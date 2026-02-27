using System;

namespace APIProject.Models;

public class EventNotification
{
    public required Guid Id { get; set; }
    public required Guid OrderId { get; set; }
    public required string Type { get; set; }
    public required string Message { get; set; }
    public bool IsSent { get; set; }
    public DateTime CreatedAt { get; set; }
}