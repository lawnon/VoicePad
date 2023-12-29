using VoicePad.Model;
using VoicePad.Services;

namespace VoicePad.ViewModel;

[QueryProperty("Note", "Note")]
public class NoteViewModel : BaseViewModel
{
    Color _editColor = Colors.Transparent;
    NoteServices _noteService;
    bool _isReadOnly = true;
    double _buttonHeight;
    string _editText = "Edit";
    string _content;/* = @"Just Testing my Writing Skills
                    the diesel engine, named after Rudolf Diesel, is an internal combustion engine 
                    in which ignition of the fuel is caused by the elevated temperature of the air 
                    in the cylinder due to mechanical compression; thus, the diesel engine is called 
                    a compression-ignition engine (CI engine). This contrasts with engines using
                    spark plug-ignition of the air-fuel mixture, such as a petrol engine (gasoline engine) 
                    or a gas engine (using a gaseous fuel like natural gas or liquefied petroleum gas).
                    
                    Introduction
                    Diesel engines work by compressing only air, or air plus residual combustion gases 
                    from the exhaust (known as exhaust gas recirculation). Air is inducted 
                    into the chamber during the intake stroke, and compressed during the compression 
                    #stroke. This increases the air temperature inside the cylinder so that atomised 
                    diesel fuel injected into the combustion chamber ignites. With the fuel being 
                    injected into the air just before combustion, the dispersion of the fuel is uneven; 
                    this is called a heterogeneous air-fuel mixture. The torque a diesel engine 
                    produces is controlled by manipulating the air-fuel ratio (); instead of 
                    throttling the intake air, the diesel engine relies on altering the amount of 
                    fuel that is injected, and the air-fuel ratio is usually high.";*/

    public Command SaveAndUpdateCommand { get; }
    public Command SaveCommand { get; }
    public Command VoiceToTextCommand { get; }
    public Command LoadNoteContentCommand { get; }
    public Command ToggelEditorCommand { get; }

    public NoteViewModel(NoteServices service)
    {
        Title = "VoicePad Note";
        _noteService = service;

        SaveAndUpdateCommand = new Command(async () => await SaveAndUpdateAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        VoiceToTextCommand = new Command(async () => await VoiceToTextAsync());
        LoadNoteContentCommand = new Command(async () => await LoadNoteContentAsync());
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

    async Task LoadNoteContentAsync()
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