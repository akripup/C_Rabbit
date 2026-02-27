using System;

namespace DBLibrary;

public class Notification
{
    public required Guid Id { get; set; }
    public required Guid OrderId { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }
}