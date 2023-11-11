using VoicePad.Model;
using VoicePad.Services;
using VoicePad.View;

namespace VoicePad.ViewModel;

public class VoicePadViewModel : BaseViewModel
{
    NoteServices noteService;
    public ObservableCollection<Note> Notes { get; } = new();

    public Command GotoNoteCommand { get; }

    public Command LoadNotesCommand { get; }    

    public Command DeleteNoteCommand { get; }

    public VoicePadViewModel(NoteServices service)
    {
        Title = "VoicePad Home";
        noteService = service;

        GotoNoteCommand = new Command<Note>(async (note) => await GotoNoteAsync(note));
        LoadNotesCommand = new Command(async () => await LoadNotesAsync());

        LoadNotesCommand.Execute(this);
    }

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
        try
        {
            IsBusy = true;
            var notes = await noteService.LoadNotes();

            if (Notes.Count != 0)
                Notes.Clear();

            foreach (var note in notes)
                Notes.Add(note);
        }
        catch (Exception ex)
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

    void DeleteNote(string path)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            noteService.DeleteNote(path);
        }
        catch(Exception ex)
        {
            Debug.WriteLine(ex);
            Shell.Current.DisplayAlert(
                "Error", $"Unable to Delete Note [{ex.Message}]", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}