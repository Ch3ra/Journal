using JournalApp.ViewModels;

namespace JournalApp.Views;

[QueryProperty(nameof(EntryId), "EntryId")]
public partial class EntryDetailPage : ContentPage
{
    public EntryDetailPage(EntryDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public string EntryId
    {
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && int.TryParse(value, out var entryId))
            {
                var viewModel = BindingContext as EntryDetailViewModel;
                if (viewModel != null)
                {
                    _ = viewModel.LoadEntryAsync(entryId);
                }
            }
        }
    }
}

