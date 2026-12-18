namespace DotaBoostTracker.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public int ServiceId { get; set; }
    public Service? Service { get; set; }

    public int CurrentMmr { get; set; }
    public int TargetMmr { get; set; }
    public int CurrentProgress { get; set; } // поточний MMR або %
    public decimal Price { get; set; }
    public string Status { get; set; } = "Нове"; // Нове, В роботі, Виконано, Скасовано
    public string? ClientComment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderLog> Logs { get; set; } = new List<OrderLog>();
}
