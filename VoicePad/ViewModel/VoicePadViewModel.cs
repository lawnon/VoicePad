using VoicePad.Model;
using VoicePad.Services;
using VoicePad.View;

namespace VoicePad.ViewModel;

public class VoicePadViewModel : BaseViewModel
{
    NoteServices noteService;
    Note activeNote;
    string content = @"Just Testing my Writing Skills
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
                    fuel that is injected, and the air-fuel ratio is usually high.";
    public ObservableCollection<Note> Notes { get; } = new();

    public Command GotoNoteCommand { get; }

    public Command LoadNotesCommand { get; }

    public Command SaveNoteCommand { get; }

    public Command DeleteNoteCommand { get; }

    public VoicePadViewModel(NoteServices service)
    {
        Title = "VoicePad Home";
        noteService = service;

        GotoNoteCommand = new Command<Note>(async (note) => await GotoNoteAsync(note));
        LoadNotesCommand = new Command(async () => await LoadNotesAsync());
        SaveNoteCommand = new Command<string>(async (content) => await SaveNoteAsync(content));

        LoadNotesCommand.Execute(this);
    }

    async Task GotoNoteAsync(Note note)
    {
        if (IsBusy)
            return;

        IsBusy = true;

        if (note is null)
            return;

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

    async Task SaveNoteAsync(string content)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            await noteService.SaveNote(content);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            await Shell.Current.DisplayAlert(
                "Error", $"Unable to Save Notes to Device [{ex.Message}]", "OK");
        }
        finally
        {
            IsBusy = false;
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