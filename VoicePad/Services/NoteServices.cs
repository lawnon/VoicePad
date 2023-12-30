using VoicePad.Libs;
using VoicePad.Model;

namespace VoicePad.Services;

public class NoteServices
{
    Dictionary<long, Note> _noteDict = new();
    string _dataDir = FileSystem.Current.AppDataDirectory;
    string _cachDir = FileSystem.Current.CacheDirectory;

    public NoteServices(){ Load(); }
     
    public async Task<Dictionary<long, Note>> LoadAsync()
    {
        var fileList = Directory.GetFiles(_dataDir, "*vpd");

        if(_noteDict.Count >= 0)
        {
            _noteDict.Clear();
        }

        if (fileList.Length <= 0)
        {
            return _noteDict;
        }


        foreach (var file in fileList)
        {
            var memory = new Memory<byte>(new byte[255]);
            var stream = new FileStream(file, FileMode.Open);

            await stream.ReadAsync(memory);

            UpdateNotes(file, Encoding.UTF8.GetString(memory.ToArray()));

            await stream.FlushAsync();
            await stream.DisposeAsync();
        } 

        return _noteDict;
    }

    public Dictionary<long, Note> Load()
    {
        var fileList = Directory.GetFiles(_dataDir, "*vpd");

        if (fileList.Length <= 0)
        {
            return _noteDict;
        }

        _noteDict.Clear();

        foreach (var file in fileList)
        {
            var span = new Span<byte>(new byte[255]);
            var stream = new FileStream(file, FileMode.Open);

            stream.Read(span);

            UpdateNotes(file, Encoding.UTF8.GetString(span));

            stream.Flush();
            stream.Dispose();
        }

        return _noteDict;
    }

    public async Task<Note> SaveAndUpdateAsync(
        string fileContent,
        string filePath = "",
        FileMode mode = FileMode.Open)
    {
        string path;

        if (filePath != "")
        {
            path = filePath;
            if (!File.Exists(path))
            {
                return null;
            }
        }
        else
        {
            path = Utils.GetPathID(_dataDir);
            if (File.Exists(path))
            {
                return null;
            }
        }

        var stream = new FileStream(path, mode);
        var memory = new ReadOnlyMemory<byte>(Encoding.UTF8.GetBytes(fileContent));

        await stream.WriteAsync(memory);
        await stream.DisposeAsync();

        return UpdateNotes(path, fileContent);
    }

    public async Task SaveAsync(
        string fileContent,
        string filePath = "",
        FileMode mode = FileMode.Open)
    {
        string path;

        if (filePath != "")
        {
            path = filePath;
            if (!File.Exists(path))
            {
                return;
            }
        }
        else
        {
            path = Utils.GetPathID(_dataDir);
            if (File.Exists(path))
            {
                return;
            }
        }

        var stream = new FileStream(path, mode);
        var memory = new ReadOnlyMemory<byte>(Encoding.UTF8.GetBytes(fileContent));

        await stream.WriteAsync(memory);
        await stream.DisposeAsync();
    }

    public async Task<string> LoadContentAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        var stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);
        var memory = new Memory<byte>(new byte[stream.Length]);

        await stream.ReadAsync(memory);
        await stream.DisposeAsync();

        return Encoding.UTF8.GetString(memory.ToArray());
    }

    public bool DeleteNote(string filePath, long hashID)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);

            return true;
        }

        return false;
    }

    private Note UpdateNotes(string path, string fileContent)
    {
        Note note = new Note()
        {
            Path = path,
            HashID = Utils.GetHashCode(path),
            Titel = Utils.GetTitel(fileContent, length: 32),
            Discription = Utils.GetDiscription(fileContent, length: 64),
            TimeStamp = File.GetLastWriteTime(path).ToString()
        };

        if (_noteDict.Keys.Contains(note.HashID))
        {
            _noteDict[note.HashID] = note;
        }
        else
        {
            _noteDict.Add(note.HashID, note);
        }

        return note;
    }
}