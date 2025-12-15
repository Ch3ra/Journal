using JournalApp.Models;
using JournalApp.ViewModels;

namespace JournalApp.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }

    private async void OnEntrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is JournalEntry selectedEntry)
        {
            await _viewModel.EditEntryCommand.ExecuteAsync(selectedEntry);
        }
    }

    private void OnOverlayTapped(object sender, EventArgs e)
    {
        // Close popup when clicking outside
        _viewModel.IsPopupVisible = false;
    }

    private void OnNewEntryButtonClicked(object sender, EventArgs e)
    {
        // Debug: Force show popup
        System.Diagnostics.Debug.WriteLine("Button clicked directly!");
        _viewModel.IsPopupVisible = true;
    }
}

