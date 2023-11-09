using VoicePad.Model;

namespace VoicePad.ViewModel;

[QueryProperty("Note", "Note")]
public class NoteViewModel : BaseViewModel
{

    public NoteViewModel() { }

    public Note Note { get; set; }
}