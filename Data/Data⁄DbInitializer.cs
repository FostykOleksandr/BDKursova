using System.Security.Cryptography;
using System.Text;
using DotaBoostTracker.Models;

namespace DotaBoostTracker.Data;

public static class DbInitializer
{
    public static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User
                {
                    Username = "admin",
                    PasswordHash = HashPassword("admin123"),
                              Role = "Admin",
                              DotaFriendId = "0"
                },
                new User
                {
                    Username = "client",
                    PasswordHash = HashPassword("client123"),
                              Role = "Client",
                              DotaFriendId = "123456789"
                }
            );
            db.SaveChanges();
        }

        if (!db.Services.Any())
        {
            db.Services.AddRange(
                new Service { Title = "Буст MMR", Description = "Підвищення рейтингу з гарантією та звітами після матчів.", BasePrice = 150 },
                new Service { Title = "Калібрування", Description = "Відігравання 10 калібрувальних ігор на максимальний результат.", BasePrice = 400 },
                new Service { Title = "Коучинг", Description = "Індивідуальний розбір реплеїв і лайнінгу з тренером (1 год).", BasePrice = 250 },
                                 new Service { Title = "Відмивання LP", Description = "Швидке зняття низького пріоритету (Single Draft).", BasePrice = 80 }
            );
            db.SaveChanges();
        }

        if (!db.Orders.Any())
        {
            var client = db.Users.First(u => u.Username == "client");
            var boost = db.Services.First(s => s.Title == "Буст MMR");

            var order = new Order
            {
                UserId = client.Id,
                ServiceId = boost.Id,
                CurrentMmr = 3000,
                TargetMmr = 3500,
                CurrentProgress = 3150,
                Price = 750,
                Status = "В роботі",
                ClientComment = "Грайте на кері, бажано без токсичності."
            };
            db.Orders.Add(order);
            db.SaveChanges();

            db.OrderLogs.AddRange(
                new OrderLog { OrderId = order.Id, Message = "Замовлення прийнято в роботу", NewProgressValue = 3000 },
                new OrderLog { OrderId = order.Id, Message = "+75 MMR (3 перемоги поспіль на Juggernaut)", NewProgressValue = 3075 },
                                  new OrderLog { OrderId = order.Id, Message = "+75 MMR (Faceless Void, Anti-Mage)", NewProgressValue = 3150 }
            );
            db.SaveChanges();
        }
    }
}
