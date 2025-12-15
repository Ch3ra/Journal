using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JournalApp.Models;
using JournalApp.Services;
using JournalApp.Views;

namespace JournalApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private List<JournalEntry> entries = new();

    [ObservableProperty]
    private JournalEntry? selectedEntry;

    [ObservableProperty]
    private bool isPopupVisible = false;

    [ObservableProperty]
    private DateTime newEntryDate = DateTime.Today;

    [ObservableProperty]
    private string newEntryTitle = string.Empty;

    [ObservableProperty]
    private string newEntryContent = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public MainViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    [RelayCommand]
    private async Task LoadEntriesAsync()
    {
        Entries = await _databaseService.GetAllEntriesAsync();
    }

    [RelayCommand]
    private void NewEntryAsync()
    {
        System.Diagnostics.Debug.WriteLine("NewEntryAsync called!");
        NewEntryDate = DateTime.Today;
        NewEntryTitle = string.Empty;
        NewEntryContent = string.Empty;
        ErrorMessage = string.Empty;
        IsPopupVisible = true;
        System.Diagnostics.Debug.WriteLine($"IsPopupVisible set to: {IsPopupVisible}");
    }

    [RelayCommand]
    private async Task SaveNewEntryAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(NewEntryTitle))
        {
            ErrorMessage = "Title is required";
            return;
        }

        var entry = new JournalEntry
        {
            EntryDate = NewEntryDate,
            Title = NewEntryTitle,
            Content = NewEntryContent
        };

        var success = await _databaseService.AddEntryAsync(entry);
        if (!success)
        {
            ErrorMessage = "An entry already exists for this date. You can only create one entry per day.";
            return;
        }

        // Close popup and refresh list
        IsPopupVisible = false;
        await LoadEntriesAsync();
    }

    [RelayCommand]
    private void CancelNewEntryAsync()
    {
        IsPopupVisible = false;
        ErrorMessage = string.Empty;
    }

    [RelayCommand]
    private async Task EditEntryAsync(JournalEntry entry)
    {
        if (entry == null) return;

        await Shell.Current.GoToAsync($"{nameof(EntryDetailPage)}?EntryId={entry.Id}");
    }

    public async Task OnAppearingAsync()
    {
        await LoadEntriesAsync();
    }
}

