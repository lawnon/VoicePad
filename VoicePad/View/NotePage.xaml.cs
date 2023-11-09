using VoicePad.ViewModel;

namespace VoicePad.View;

public partial class  NotePage: ContentPage
{
	public NotePage(NoteViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
    }
}