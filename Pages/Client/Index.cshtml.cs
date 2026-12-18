using System.Security.Claims;
using DotaBoostTracker.Data;
using DotaBoostTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Pages.Client;

[Authorize(Roles = "Client")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Order> Orders { get; set; } = new();
    public List<Service> Services { get; set; } = new();

    public int ActiveCount { get; set; }
    public int CompletedCount { get; set; }
    public int TotalMmrGained { get; set; }
    public decimal TotalSpent { get; set; }

    [BindProperty(SupportsGet = true)] public string? StatusFilter { get; set; }

    [BindProperty] public int ServiceId { get; set; }
    [BindProperty] public int CurrentMmr { get; set; } = 2000;
    [BindProperty] public int TargetMmr { get; set; } = 2500;
    [BindProperty] public string? ClientComment { get; set; }

    public async Task OnGetAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Services = await _db.Services.OrderBy(s => s.Id).ToListAsync();

        var allUserOrders = await _db.Orders
        .Include(o => o.Service)
        .Where(o => o.UserId == userId)
        .OrderByDescending(o => o.CreatedAt)
        .ToListAsync();

        ActiveCount = allUserOrders.Count(o => o.Status is "Нове" or "В роботі");
        CompletedCount = allUserOrders.Count(o => o.Status == "Виконано");
        TotalMmrGained = allUserOrders.Sum(o => Math.Max(0, Math.Min(o.CurrentProgress, o.TargetMmr) - o.CurrentMmr));
        TotalSpent = allUserOrders.Where(o => o.Status != "Скасовано").Sum(o => o.Price);

        Orders = string.IsNullOrWhiteSpace(StatusFilter) || StatusFilter == "Всі"
        ? allUserOrders
        : allUserOrders.Where(o => o.Status == StatusFilter).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var service = await _db.Services.FindAsync(ServiceId);
        if (service == null) return RedirectToPage();

        var diff = Math.Max(0, TargetMmr - CurrentMmr);
        var price = service.BasePrice + (diff * 1.5m);

        var order = new Order
        {
            UserId = userId,
            ServiceId = ServiceId,
            CurrentMmr = CurrentMmr,
            TargetMmr = Math.Max(CurrentMmr, TargetMmr),
            CurrentProgress = CurrentMmr,
            Price = price,
            Status = "Нове",
            ClientComment = ClientComment?.Trim()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _db.OrderLogs.Add(new OrderLog
        {
            OrderId = order.Id,
            Message = "Замовлення створено клієнтом",
            NewProgressValue = CurrentMmr
        });
        await _db.SaveChangesAsync();

        return RedirectToPage();
    }

    public static (string Name, string Color) GetRank(int mmr) => mmr switch
    {
        < 770 => ("Herald", "text-slate-400"),
        < 1540 => ("Guardian", "text-lime-400"),
        < 2310 => ("Crusader", "text-emerald-400"),
        < 3080 => ("Archon", "text-sky-400"),
        < 3850 => ("Legend", "text-indigo-400"),
        < 4620 => ("Ancient", "text-purple-400"),
        < 5620 => ("Divine", "text-amber-400"),
        _ => ("Immortal", "text-rose-400")
    };
}
