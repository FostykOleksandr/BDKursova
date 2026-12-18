namespace DotaBoostTracker.Models;

public class Service
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
