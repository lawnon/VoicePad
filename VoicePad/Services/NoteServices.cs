using Microsoft.Maui.Storage;
using System;
using System.Formats.Asn1;
using System.Security.Cryptography.X509Certificates;
using VoicePad.Libs;
using VoicePad.Model;

namespace VoicePad.Services;

public class NoteServices
{
    char[] buffer = new char[64];
    char[] buff = new char[2048];
    List<Note> noteList = new();
    string dataDir = FileSystem.Current.AppDataDirectory;
    string cachDir = FileSystem.Current.CacheDirectory;

    public async Task<List<Note>> LoadNotes()
    {
        var fileList = Directory.GetFiles(dataDir);

        if (fileList.Length <= 0)
            return noteList;

        if (noteList.Count >= 0)
            noteList.Clear();

        foreach (var file in fileList)
        {
            var timestamp = File.GetLastWriteTime(file);
            using var stream = new StreamReader(file);
            var titel = await stream.ReadLineAsync();
            await stream.ReadBlockAsync(buffer, 0, buffer.Length);

            noteList.Add(new Note()
            {
                Path = file,
                Titel = titel?.Trim(),
                Discription = new string(buffer)?.Trim(),
                TimeStamp = timestamp.ToString()
            });

            await stream.BaseStream.FlushAsync();
            stream.Close();
        }

        return noteList;
    }

    public async Task SaveNote(string filePath, string fileContent, bool append = false)
    {
        using var stream = new StreamWriter(filePath, append);
        await stream.WriteAsync(fileContent);

        stream.BaseStream.Flush();
        stream.Close();
    }

    public async Task SaveNote(string fileContent)
    {
        await SaveNote($"{dataDir}/VoicePad_{noteList.Count}", fileContent);
    }

    public async Task<string> LoadNoteContent(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        using var stream = new StreamReader(filePath);
        return await stream.ReadToEndAsync();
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
}