namespace JournalApp.Models;

public class JournalEntry
{
    public int Id { get; set; }
    public DateTime EntryDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

