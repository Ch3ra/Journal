using JournalApp.Data;
using JournalApp.Models;
using Microsoft.EntityFrameworkCore;

namespace JournalApp.Services;

public class DatabaseService
{
    private readonly AppDbContext _context;

    public DatabaseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<JournalEntry>> GetAllEntriesAsync()
    {
        return await _context.JournalEntries
            .OrderByDescending(e => e.EntryDate)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetEntryByDateAsync(DateTime date)
    {
        var dateOnly = date.Date;
        return await _context.JournalEntries
            .FirstOrDefaultAsync(e => e.EntryDate.Date == dateOnly);
    }

    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        return await _context.JournalEntries.FindAsync(id);
    }

    public async Task<bool> AddEntryAsync(JournalEntry entry)
    {
        // Check if entry already exists for this date
        var existingEntry = await GetEntryByDateAsync(entry.EntryDate);
        if (existingEntry != null)
            return false; // One entry per day rule

        entry.CreatedAt = DateTime.Now;
        entry.UpdatedAt = DateTime.Now;
        entry.EntryDate = entry.EntryDate.Date; // Store only date part

        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateEntryAsync(JournalEntry entry)
    {
        var existingEntry = await _context.JournalEntries.FindAsync(entry.Id);
        if (existingEntry == null)
            return false;

        // Check if trying to change date to a date that already has an entry
        if (existingEntry.EntryDate.Date != entry.EntryDate.Date)
        {
            var dateEntry = await GetEntryByDateAsync(entry.EntryDate);
            if (dateEntry != null && dateEntry.Id != entry.Id)
                return false; // Another entry exists for this date
        }

        existingEntry.EntryDate = entry.EntryDate.Date;
        existingEntry.Title = entry.Title;
        existingEntry.Content = entry.Content;
        existingEntry.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteEntryAsync(int id)
    {
        var entry = await _context.JournalEntries.FindAsync(id);
        if (entry == null)
            return false;

        _context.JournalEntries.Remove(entry);
        await _context.SaveChangesAsync();
        return true;
    }
}

