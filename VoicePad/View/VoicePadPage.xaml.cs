using VoicePad.Services;
using VoicePad.ViewModel;

namespace VoicePad.View;

public partial class VoicePadPage : ContentPage
{
    public VoicePadPage(VoicePadViewModel viewModel)
    {
        InitializeComponent(); 
        BindingContext = viewModel;
    }
}

