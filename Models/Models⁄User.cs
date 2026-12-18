namespace DotaBoostTracker.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Client"; // "Client" або "Admin"
    public string? DotaFriendId { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
