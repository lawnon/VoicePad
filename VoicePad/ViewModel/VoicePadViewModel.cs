using System.Reflection.Metadata.Ecma335;
using VoicePad.Model;
using VoicePad.Services;
using VoicePad.View;

namespace VoicePad.ViewModel;

public class VoicePadViewModel : BaseViewModel
{
    NoteServices _noteService;
    Note _selectedNote = null;
    int _selectedId;

    public Note SelectedNote
    {
        get => _selectedNote;
        set
        {
            if (_selectedNote != value)
            {
                _selectedNote = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<Note> Notes
    {
        get;
    } = new();

    public VoicePadViewModel(NoteServices service)
    {
        Title = "VoicePad Home";
        _noteService = service;

        GotoNoteCommand = new Command<Note>(async (note) => await GotoNoteAsync(note));
        LoadNotesCommand = new Command(async () => await LoadNotesAsync());
        DeleteNoteCommand = new Command<Note>(async (note) => await DeleteNote(note));
    }

    public Command GotoNoteCommand { get; }

    public Command LoadNotesCommand { get; }

    public Command DeleteNoteCommand { get; }

    public void Load()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            _noteService.Load();

        }
        catch (Exception ex)
        {
            //HandleException(ex);
        }
        finally
        {
            IsBusy = false;
            IsLoading = false;
        }
    }

    async Task GotoNoteAsync(Note note)
    {
        if (IsBusy)
        {
            return;
        }

        try
        {

            IsBusy = true;

            if (note is null)
            {
                note = new Note();
            }

            await Shell.Current.GoToAsync($"{nameof(NotePage)}",
                new Dictionary<string, object>
                {
                    {"Note", note }
                });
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

    async Task LoadNotesAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            var notes = await _noteService.LoadAsync();

            if (Notes.Count != 0)
            {
                Notes.Clear();
            }

            foreach (var note in notes.Values)
            {
                Notes.Add(note);
            }
        }
        catch (Exception ex)
        {
            await HandleException(ex);
        }
        finally
        {
            IsBusy = false;
            IsLoading = false;
        }
    }

    async Task DeleteNote(Note note)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            if (note.Path is not null)
            {
                if(_noteService.DeleteNote(note.Path, note.HashID))
                {
                    Notes.Remove(note);
                }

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
}