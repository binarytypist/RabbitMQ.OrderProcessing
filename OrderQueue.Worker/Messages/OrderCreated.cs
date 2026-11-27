namespace OrderQueue.Worker.Messages;

public sealed class OrderCreated
{
    public Guid OrderId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }
}