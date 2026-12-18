using DotaBoostTracker.Data;
using DotaBoostTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Order> Orders { get; set; } = new();
    public int TotalCount { get; set; }
    public int NewCount { get; set; }
    public int InProgressCount { get; set; }
    public int CompletedCount { get; set; }
    public decimal TotalRevenue { get; set; }

    [BindProperty(SupportsGet = true)] public string? StatusFilter { get; set; }
    [BindProperty(SupportsGet = true)] public string? SearchQuery { get; set; }

    public async Task OnGetAsync()
    {
        var allOrders = await _db.Orders
        .Include(o => o.User)
        .Include(o => o.Service)
        .OrderByDescending(o => o.CreatedAt)
        .ToListAsync();

        TotalCount = allOrders.Count;
        NewCount = allOrders.Count(o => o.Status == "Нове");
        InProgressCount = allOrders.Count(o => o.Status == "В роботі");
        CompletedCount = allOrders.Count(o => o.Status == "Виконано");
        TotalRevenue = allOrders.Where(o => o.Status != "Скасовано").Sum(o => o.Price);

        var filtered = allOrders.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(StatusFilter) && StatusFilter != "Всі")
        {
            filtered = filtered.Where(o => o.Status == StatusFilter);
        }

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var q = SearchQuery.Trim().ToLower();
            filtered = filtered.Where(o =>
            o.Id.ToString().Contains(q) ||
            (o.User?.Username.ToLower().Contains(q) ?? false) ||
            (o.Service?.Title.ToLower().Contains(q) ?? false));
        }

        Orders = filtered.ToList();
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
