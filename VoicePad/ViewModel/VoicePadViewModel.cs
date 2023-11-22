using System.Collections;
using VoicePad.Model;
using VoicePad.Services;
using VoicePad.View;

namespace VoicePad.ViewModel;

public class VoicePadViewModel : BaseViewModel
{
    NoteServices _noteService;
    Note _selectedNote = null;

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

    public ObservableCollection<Note> Notes { get; } = new();

    public VoicePadViewModel(NoteServices service)
    {
        Title = "VoicePad Home";
        _noteService = service;

        GotoNoteCommand = new Command<Note>(async (note) => await GotoNoteAsync(note));
        LoadNotesCommand = new Command(async () => await LoadNotesAsync());
        SelectNoteCommand = new Command<Note>((note) => SelectNote(note));
    }

    public Command GotoNoteCommand { get; }

    public Command LoadNotesCommand { get; }

    public Command OnSwipeCommand { get; }

    public Command SelectNoteCommand { get; }

    async Task GotoNoteAsync(Note note)
    {
        if (IsBusy)
            return;

        IsBusy = true;

        if (note is null)
            note = new Note();

        await Shell.Current.GoToAsync($"{nameof(NotePage)}",
            new Dictionary<string, object>
            {
                {"Note", note }
            });

        IsBusy = false;
    }

    async Task LoadNotesAsync()
    {
        if (IsBusy is true)
            return;

        try
        {
            IsBusy = true;
            var notes = await _noteService.LoadNotes();

            if (Notes.Count != 0)
                Notes.Clear();

            foreach (var note in notes)
                Notes.Add(note);
        }
        catch (NullReferenceException ex)
        {
            Debug.WriteLine(ex);
            await Shell.Current.DisplayAlert(
                "Error!", $"Unable to Load Notes from Device [{ex.Message}]", "OK");
        }
        finally
        {
            IsBusy = false;
            IsLoading = false;
        }
    }

    async Task OnSwipedAsync(Note note)
    {
        if (IsBusy is true)
            return;
        try
        {
            IsBusy = true;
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

    void SelectNote(Note note)
    {
        SelectedNote = note;
    }
}