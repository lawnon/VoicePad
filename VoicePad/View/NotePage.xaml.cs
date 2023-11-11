using VoicePad.ViewModel;

namespace VoicePad.View;

public partial class  NotePage: ContentPage
{
    NoteViewModel _viewModel;

    public NotePage(NoteViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
		BindingContext = _viewModel;
	}

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        _viewModel.LoadNoteContentCommand.Execute(this);
    }
}