using VoicePad.Services;
using VoicePad.ViewModel;

namespace VoicePad.View;

public partial class VoicePadPage : ContentPage
{
    VoicePadViewModel _viewModel;
    public VoicePadPage(VoicePadViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.LoadNotesCommand.Execute(this);
    }
}

