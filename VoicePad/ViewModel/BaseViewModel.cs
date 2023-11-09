using System.Security.Cryptography.X509Certificates;
using VoicePad.Libs;
namespace VoicePad.ViewModel;

public class BaseViewModel : INotifyPropertyChanged
{
    bool isBusy;
    bool isNotBusy;
    bool isLoading;
    string title;

    public string Title
    {
        get => title;
        set
        {
            if (title == value)
                return;
            title = value;
            OnPropertyChanged();
        }
    }

    public bool IsBusy
    {
        get => isBusy;
        set
        {
            if (isBusy == value)
                return;
            isBusy = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsNotBusy));
        }
    }

    public bool IsNotBusy => !IsBusy;

    public bool IsLoading
    {
        get => isLoading;
        set
        {
            if (isLoading == value)
                return;
            isLoading = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public void OnPropertyChanged([CallerMemberName]string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}