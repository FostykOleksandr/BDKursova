using DotaBoostTracker.Data;
using DotaBoostTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Pages.Admin;

[Authorize(Roles = "Admin")]
public class EditOrderModel : PageModel
{
    private readonly AppDbContext _db;
    public EditOrderModel(AppDbContext db) => _db = db;

    public Order? Order { get; set; }
    public List<OrderLog> Logs { get; set; } = new();

    [BindProperty] public int OrderId { get; set; }
    [BindProperty] public string Status { get; set; } = string.Empty;
    [BindProperty] public int CurrentProgress { get; set; }
    [BindProperty] public string? LogMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Order = await _db.Orders
        .Include(o => o.User)
        .Include(o => o.Service)
        .FirstOrDefaultAsync(o => o.Id == id);

        if (Order == null) return NotFound();

        OrderId = Order.Id;
        Status = Order.Status;
        CurrentProgress = Order.CurrentProgress;

        Logs = await _db.OrderLogs
        .Where(l => l.OrderId == id)
        .OrderByDescending(l => l.CreatedAt)
        .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var order = await _db.Orders.FindAsync(OrderId);
        if (order == null) return NotFound();

        var oldStatus = order.Status;
        var oldProgress = order.CurrentProgress;

        order.Status = Status;
        order.CurrentProgress = CurrentProgress;

        // Якщо адмін написав коментар або змінив статус/MMR — додаємо запис в історію
        if (!string.IsNullOrWhiteSpace(LogMessage) || oldStatus != Status || oldProgress != CurrentProgress)
        {
            var message = !string.IsNullOrWhiteSpace(LogMessage)
            ? LogMessage.Trim()
            : $"Оновлено статус: {oldStatus} → {Status} (прогрес: {CurrentProgress} MMR)";

            _db.OrderLogs.Add(new OrderLog
            {
                OrderId = order.Id,
                Message = message,
                NewProgressValue = CurrentProgress
            });
        }

        await _db.SaveChangesAsync();
        return RedirectToPage(new { id = OrderId });
    }
}
