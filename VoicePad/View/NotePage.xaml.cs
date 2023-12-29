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

        _viewModel.LoadNoteContentCommand.Execute(args);
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        _viewModel.ButtonHeight = height * 0.07;
    }

    protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
    {
        base.OnNavigatingFrom(args);

        _viewModel.SaveCommand.Execute(args);
    }
}