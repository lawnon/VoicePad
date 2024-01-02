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
        BindingContext = _viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        _viewModel.LoadNotesCommand.Execute(null);
    }
}

