using System.Security.Claims;
using DotaBoostTracker.Data;
using DotaBoostTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Pages.Client;

[Authorize(Roles = "Client")]
public class OrderModel : PageModel
{
    private readonly AppDbContext _db;
    public OrderModel(AppDbContext db) => _db = db;

    public Order? Order { get; set; }
    public List<OrderLog> Logs { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Order = await _db.Orders
            .Include(o => o.Service)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (Order == null) return NotFound();

        Logs = await _db.OrderLogs
            .Where(l => l.OrderId == id)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return Page();
    }
}