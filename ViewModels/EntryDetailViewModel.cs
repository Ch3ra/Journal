using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JournalApp.Models;
using JournalApp.Services;

namespace JournalApp.ViewModels;

public partial class EntryDetailViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;
    private int? _entryId;

    [ObservableProperty]
    private DateTime entryDate = DateTime.Today;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string content = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isEditing = false;

    [ObservableProperty]
    private string pageTitle = "New Entry";

    public EntryDetailViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task LoadEntryAsync(int entryId)
    {
        _entryId = entryId;
        IsEditing = true;
        PageTitle = "Edit Entry";

        var entry = await _databaseService.GetEntryByIdAsync(entryId);
        if (entry != null)
        {
            EntryDate = entry.EntryDate;
            Title = entry.Title;
            Content = entry.Content;
        }
    }

    [RelayCommand]
    private async Task SaveEntryAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "Title is required";
            return;
        }

        var entry = new JournalEntry
        {
            Id = _entryId ?? 0,
            EntryDate = EntryDate,
            Title = Title,
            Content = Content
        };

        bool success;
        if (IsEditing && _entryId.HasValue)
        {
            success = await _databaseService.UpdateEntryAsync(entry);
            if (!success)
            {
                ErrorMessage = "Failed to update entry. An entry may already exist for this date.";
                return;
            }
        }
        else
        {
            success = await _databaseService.AddEntryAsync(entry);
            if (!success)
            {
                ErrorMessage = "An entry already exists for this date. You can only create one entry per day.";
                return;
            }
        }

        // Navigate back
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteEntryAsync()
    {
        if (!IsEditing || !_entryId.HasValue)
            return;

        var page = Shell.Current.CurrentPage;
        var confirmed = await page.DisplayAlert(
            "Delete Entry",
            "Are you sure you want to delete this entry?",
            "Yes",
            "No");

        if (!confirmed)
            return;

        var success = await _databaseService.DeleteEntryAsync(_entryId.Value);
        if (success)
        {
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            ErrorMessage = "Failed to delete entry";
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}

