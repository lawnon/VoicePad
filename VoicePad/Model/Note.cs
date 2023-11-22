namespace VoicePad.Model;

/// <summary>
/// Class Containing Data used to discribe a Note Data
/// and Functionality
/// </summary>
public class Note
{
    #region private members
    long _hashID;

    string _path;
    string _titel = "";
    string _image;
    string _discription;
    string _timeStamp;
    #endregion

    /// <summary>
    /// Instancetiats a new <see cref="Note"/> class
    /// With out any Parameters initialisation
    /// </summary>
    public Note() { }

    /// <summary>
    /// Instancetiats a new <see cref="Note"/> class
    /// </summary>
    /// <param name="image">Resource Id of Image</param>
    /// <param name="name">Note Name</param>
    /// <param name="discription">Note Discription</param>
    public Note(int hashID, string name, string discription)
    {
        _hashID = hashID;
        _path = name;
        _discription = discription;
        _timeStamp = DateTime.Now.ToString();
    }

    /// <summary>
    /// Instancetiats a new <see cref="Note"/> class
    /// </summary>
    /// <param name="image">Resource Id of Image</param>
    /// <param name="name">Note Name</param>
    /// <param name="discription">Note Discription</param>
    /// <param name="imageID">Note Image Identification</param>
    public Note(int hashID, string name, string discription, string image)
    {
        _hashID = hashID;
        _path = name;
        _discription = discription;
        _image = image;
        _timeStamp = DateTime.Now.ToString();
    }

    public long HashID { get { return _hashID; } set { _hashID = value; } }
    public string Path { get { return _path; } set { _path = value; } }
    public string Titel { get { return _titel; } set { _titel = value; } } 
    public string Image { get { return _image; } set { _image = value; } }
    public string Discription { get { return _discription; } set { _discription = value; } }
    public string TimeStamp { get { return _timeStamp; } set { _timeStamp = value; } }
}