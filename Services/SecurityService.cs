using System.Security.Cryptography;
using System.Text;
using JournalApp.Data;
using JournalApp.Models;

namespace JournalApp.Services;

public class SecurityService
{
    private readonly AppDbContext _context;

    public SecurityService(AppDbContext context)
    {
        _context = context;
    }

    public string HashPin(string pin)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    public bool VerifyPin(string pin, string hash)
    {
        var inputHash = HashPin(pin);
        return inputHash == hash;
    }

    public bool IsUserSetup()
    {
        return _context.Users.Any();
    }

    public async Task<(bool Success, string ErrorMessage)> CreateUserAsync(string name, string pin)
    {
        try
        {
            if (IsUserSetup())
                return (false, "User already exists. Please login instead.");

            var user = new User
            {
                Name = name,
                PinHash = HashPin(pin)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            // Database schema issue
            System.Diagnostics.Debug.WriteLine($"Database error creating user: {ex.Message}");
            return (false, "Database error. Please restart the app to fix the database.");
        }
        catch (Exception ex)
        {
            // Log error - database might need migration
            System.Diagnostics.Debug.WriteLine($"Error creating user: {ex.Message}");
            return (false, $"Error: {ex.Message}");
        }
    }

    public Task<bool> VerifyUserPinAsync(string name, string pin)
    {
        var user = _context.Users.FirstOrDefault(u => u.Name == name);
        if (user == null)
            return Task.FromResult(false);

        return Task.FromResult(VerifyPin(pin, user.PinHash));
    }
}

