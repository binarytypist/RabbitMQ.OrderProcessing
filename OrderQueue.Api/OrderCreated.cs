
namespace OrderQueue.Api.Messages;

public sealed class OrderCreated
{
    public Guid OrderId { get; set; } = Guid.NewGuid();

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
