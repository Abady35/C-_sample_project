using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using EksiSozlukClone.Models;

namespace EksiSozlukClone.ViewModels;

/// <summary>
/// Ana pencere için veri bağlama (Data Binding) ve iş mantığını yöneten ViewModel.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    private readonly User _adminUser = new("sozluk_admin", UserRole.Admin);
    private readonly User _normalUser = new("caylak_yazar", UserRole.User);

    private User _currentUser;
    private Topic? _selectedTopic;
    private string _newTopicTitle = string.Empty;
    private string _newEntryContent = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Topic> Topics { get; } = new();

    public User CurrentUser
    {
        get => _currentUser;
        private set
        {
            _currentUser = value;
            OnPropertyChanged();
        }
    }

    public Topic? SelectedTopic
    {
        get => _selectedTopic;
        set
        {
            _selectedTopic = value;
            OnPropertyChanged();
        }
    }

    public string NewTopicTitle
    {
        get => _newTopicTitle;
        set
        {
            _newTopicTitle = value;
            OnPropertyChanged();
        }
    }

    public string NewEntryContent
    {
        get => _newEntryContent;
        set
        {
            _newEntryContent = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel(User? initialUser = null)
    {
        _currentUser = initialUser ?? _adminUser;
        SeedData();
    }

    /// <summary>
    /// Uygulama açılışında örnek başlık ve entry'leri yükler.
    /// </summary>
    private void SeedData()
    {
        var t1 = new Topic("c# ve avalonia ui");
        t1.Entries.Add(new Entry(_adminUser, "cross-platform masaüstü uygulama geliştirmek için harika bir ikili."));
        t1.Entries.Add(new Entry(_normalUser, "xaml bilenler için öğrenme eğrisi oldukça düşük."));

        var t2 = new Topic("nesne tabanlı programlama");
        t2.Entries.Add(new Entry(_normalUser, "kapsülleme (encapsulation) doğru kullanıldığında kodu çok temiz tutar."));

        Topics.Add(t1);
        Topics.Add(t2);
        SelectedTopic = t1;
    }

    /// <summary>
    /// Test amacıyla Admin ve Normal Kullanıcı arasında geçiş yapar.
    /// </summary>
    public void ToggleRole()
    {
        CurrentUser = CurrentUser.Role == UserRole.Admin ? _normalUser : _adminUser;
    }

    /// <summary>
    /// Yeni bir başlık oluşturur ve seçili hale getirir.
    /// </summary>
    public void AddTopic()
    {
        var title = NewTopicTitle.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(title)) return;

        var topic = new Topic(title);
        Topics.Add(topic);
        SelectedTopic = topic;
        NewTopicTitle = string.Empty;
    }

    /// <summary>
    /// Seçili başlığın altına mevcut kullanıcı adına yeni entry ekler.
    /// </summary>
    public void AddEntry()
    {
        if (SelectedTopic is null || string.IsNullOrWhiteSpace(NewEntryContent)) return;

        SelectedTopic.Entries.Add(new Entry(CurrentUser, NewEntryContent.Trim()));
        NewEntryContent = string.Empty;
    }

    /// <summary>
    /// Yetki kontrolü yaparak seçili başlık altındaki entry'yi siler.
    /// </summary>
    public void DeleteEntry(Entry? entry)
    {
        if (SelectedTopic is null || entry is null) return;

        if (entry.CanDelete(CurrentUser))
        {
            SelectedTopic.Entries.Remove(entry);
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
