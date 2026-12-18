using DotaBoostTracker.Data;
using DotaBoostTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DotaBoostTracker.Pages;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _db;
    public RegisterModel(AppDbContext db) => _db = db;

    [BindProperty] public string Username { get; set; } = string.Empty;
    [BindProperty] public string Password { get; set; } = string.Empty;
    [BindProperty] public string? DotaFriendId { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (await _db.Users.AnyAsync(u => u.Username == Username))
        {
            ErrorMessage = "Користувач із таким логіном уже існує.";
            return Page();
        }

        _db.Users.Add(new User
        {
            Username = Username.Trim(),
            PasswordHash = DbInitializer.HashPassword(Password),
            Role = "Client",
            DotaFriendId = DotaFriendId?.Trim()
        });
        await _db.SaveChangesAsync();

        return RedirectToPage("/Login");
    }
}