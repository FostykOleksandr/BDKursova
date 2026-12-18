using DotaBoostTracker.Data;
using DotaBoostTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ServicesModel : PageModel
{
    private readonly AppDbContext _db;
    public ServicesModel(AppDbContext db) => _db = db;

    public List<Service> Services { get; set; } = new();

    [BindProperty] public string Title { get; set; } = string.Empty;
    [BindProperty] public string Description { get; set; } = string.Empty;
    [BindProperty] public decimal BasePrice { get; set; }

    [TempData] public string? StatusMessage { get; set; }
    [TempData] public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        Services = await _db.Services.OrderBy(s => s.Id).ToListAsync();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (!string.IsNullOrWhiteSpace(Title))
        {
            _db.Services.Add(new Service
            {
                Title = Title.Trim(),
                             Description = Description?.Trim() ?? string.Empty,
                             BasePrice = BasePrice
            });
            await _db.SaveChangesAsync();
            StatusMessage = $"Послугу «{Title.Trim()}» додано.";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(int id, string title, string description, decimal basePrice)
    {
        var service = await _db.Services.FindAsync(id);
        if (service != null && !string.IsNullOrWhiteSpace(title) && basePrice >= 0)
        {
            service.Title = title.Trim();
            service.Description = description?.Trim() ?? string.Empty;
            service.BasePrice = basePrice;
            await _db.SaveChangesAsync();
            StatusMessage = $"Послугу «{service.Title}» оновлено.";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var service = await _db.Services
        .Include(s => s.Orders)
        .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null) return RedirectToPage();

        if (service.Orders.Any())
        {
            ErrorMessage = $"Не можна видалити послугу «{service.Title}», оскільки на неї вже є замовлення ({service.Orders.Count} шт.).";
            return RedirectToPage();
        }

        _db.Services.Remove(service);
        await _db.SaveChangesAsync();
        StatusMessage = $"Послугу «{service.Title}» видалено.";
        return RedirectToPage();
    }
}
