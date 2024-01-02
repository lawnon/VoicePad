using VoicePad.Model;
using VoicePad.Services;

namespace VoicePad.ViewModel;

[QueryProperty("Note", "Note")]
public class NoteViewModel : BaseViewModel
{
    Color _editColor = Colors.,Beige;
    NoteServices _noteService;
    bool _isReadOnly = false;
    double _buttonHeight;
    string _editText = "Edit";
    string _content = string.Empty;
    public Command SaveAndUpdateCommand { get; }
    public Command SaveCommand { get; }
    public Command VoiceToTextCommand { get; }
    public Command ToggelEditorCommand { get; }

    public NoteViewModel(NoteServices service)
    {
        Title = "VoicePad Note";
        _noteService = service;

        SaveAndUpdateCommand = new Command(async () => await SaveAndUpdateAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        VoiceToTextCommand = new Command(async () => await VoiceToTextAsync());
        ToggelEditorCommand = new Command(ToggelEditor);
    }

    public Note Note { get; set; }

    public Color EditColor
    {
        get => _editColor;
        set
        {
            if (_editColor == value)
                return;
            _editColor = value;
            OnPropertyChanged();
        }
    }

    public bool IsReadOnly
    {
        get => _isReadOnly;
        set
        {
            if (_isReadOnly == value)
                return;
            _isReadOnly = value;
            OnPropertyChanged();
        }
    }

    public double ButtonHeight
    {
        get => _buttonHeight;
        set
        {
            if (_buttonHeight != value)
            {
                _buttonHeight = value;
                OnPropertyChanged();
            }
        }
    }

    public string Edit
    {
        get => _editText;
        set
        {
            if (_editText != value)
            {
                _editText = value;
                OnPropertyChanged();
            }
        }
    }

    public string Content
    {
        get => _content;
        set
        {
            if (_content == value)
                return;
            _content = value;
            OnPropertyChanged();
        }
    }

    public async Task LoadNoteContentAsync()
    {
        if (IsBusy || Note is null)
            return;

        try
        {
            IsBusy = true;
            Content = await _noteService.LoadContentAsync(Note.Path);

        }
        catch (Exception ex)
        {
            await HandleException(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    async Task SaveAndUpdateAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
             IsBusy = true;

            if (Note.Path is null)
            {
                if (Content is not null)
                {
                    Note = await _noteService.SaveAndUpdateAsync(
                        Content, 
                        mode: FileMode.OpenOrCreate);
                    OnPropertyChanged(nameof(Note));
                }
            }
            else
            {
                Note = await _noteService.SaveAndUpdateAsync(Content, Note.Path);
                OnPropertyChanged(nameof(Note));
            }

        }
        catch (Exception ex)
        {
            await HandleException(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    async Task SaveAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            if (Note.Path is null)
            {
                if (Content is not null)
                {
                    await _noteService.SaveAsync(
                        Content,
                        mode: FileMode.OpenOrCreate);
                    OnPropertyChanged(nameof(Note));
                }
            }
            else
            {
                await _noteService.SaveAsync(Content, Note.Path);
                OnPropertyChanged(nameof(Note));
            }

        }
        catch (Exception ex)
        {
            await HandleException(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    async Task VoiceToTextAsync()
    {
        if (IsBusy)
            return;

        try
        {
            //Todo: Implement Async Recording and display to Screen
        }
        catch (Exception ex)
        {
            await HandleException(ex);
        }
        finally
        {
            IsBusy = false;
        }

    }

    void ToggelEditor()
    {
        if (IsReadOnly)
        {
            IsReadOnly = false;
            EditColor = Colors.Beige;
        }
        else
        {
            IsReadOnly = true;
            EditColor = Colors.Transparent;
        }
    }
}