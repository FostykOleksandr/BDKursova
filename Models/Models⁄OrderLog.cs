namespace DotaBoostTracker.Models;

public class OrderLog
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public string Message { get; set; } = string.Empty;
    public int NewProgressValue { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
