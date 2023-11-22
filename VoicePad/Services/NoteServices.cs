using Microsoft.Maui.Storage;
using System;
using System.Collections;
using System.Formats.Asn1;
using System.Security.Cryptography.X509Certificates;
using VoicePad.Libs;
using VoicePad.Model;

namespace VoicePad.Services;

public class NoteServices
{
    Dictionary<long, Note> _noteDict = new();
    string _dataDir = FileSystem.Current.AppDataDirectory;
    string _cachDir = FileSystem.Current.CacheDirectory;

    public async Task<IEnumerable<Note>> LoadNotes()
    {
        var fileList = Directory.GetFiles(_dataDir, "*vpd");

        if (fileList.Length <= 0)
            return _noteDict.Values;

        if (_noteDict.Count >= 0)
            _noteDict.Clear();
             
        foreach (var file in fileList)
        {
            var memory = new Memory<byte>(new byte[255]);
            var stream = new FileStream(file, FileMode.Open);

            await stream.ReadAsync(memory);

            UpdateNotes(file, Encoding.UTF8.GetString(memory.ToArray()));

            await stream.FlushAsync();
            await stream.DisposeAsync();
        }

        return _noteDict.Values;
    }

    public async Task<Note> SaveNote(string fileContent)
    {
        string path = Utils.GetPathID(_dataDir);

        if (File.Exists(path))
            return null;

        return await SaveNote(path, fileContent, FileMode.Create);
    }

    public async Task<Note> SaveNote(string filePath, string fileContent, FileMode mode = FileMode.Open)
    {
        var stream = new FileStream(filePath, mode);
        var memory = new ReadOnlyMemory<byte>(Encoding.UTF8.GetBytes(fileContent));

        await stream.WriteAsync(memory);
        await stream.DisposeAsync();

        return UpdateNotes(filePath, fileContent);
    }

    public async Task<string> LoadNoteContent(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        var stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite);
        var memory = new Memory<byte>(new byte[stream.Length]);

        await stream.ReadAsync(memory);
        await stream.DisposeAsync();

        return Encoding.UTF8.GetString(memory.ToArray());
    }

    public bool DeleteNote(string filePath)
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

        if (
            _noteDict.Keys.Contains(note.HashID))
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