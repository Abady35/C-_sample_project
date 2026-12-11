using System;
using System.Collections.ObjectModel;

namespace EksiSozlukClone.Models;

/// <summary>
/// Kullanıcı yetki rollerini tanımlar.
/// </summary>
public enum UserRole
{
    User,
    Admin
}

/// <summary>
/// Sözlük yazarını/kullanıcısını temsil eden temel sınıf.
/// </summary>
public class User
{
    public string Username { get; }
    public UserRole Role { get; }

    // Role göre UI'da gösterilecek rozet metni
    public string BadgeText => Role == UserRole.Admin ? "ADMIN" : "KULLANICI";

    // Role göre rozet arka plan rengi (Hex)
    public string BadgeColor => Role == UserRole.Admin ? "#D32F2F" : "#2E7D32";

    public User(string username, UserRole role)
    {
        Username = username;
        Role = role;
    }
}

/// <summary>
/// Başlık altına yazılan her bir yorumu (entry) temsil eder.
/// </summary>
public class Entry
{
    public User Author { get; }
    public string Content { get; }
    public DateTime CreatedAt { get; }

    // UI'da okunabilir tarih formatı
    public string FormattedDate => CreatedAt.ToString("dd.MM.yyyy HH:mm");

    public Entry(User author, string content)
    {
        Author = author;
        Content = content;
        CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// Mevcut kullanıcının bu entry'yi silme yetkisi olup olmadığını kontrol eder.
    /// Admin tüm entry'leri, normal kullanıcı sadece kendi entry'sini silebilir.
    /// </summary>
    public bool CanDelete(User currentUser) =>
        currentUser.Role == UserRole.Admin || Author.Username == currentUser.Username;
}

/// <summary>
/// Sol menüde listelenen ve altında entry'ler barındıran başlık sınıfı.
/// </summary>
public class Topic
{
    public string Title { get; }
    public ObservableCollection<Entry> Entries { get; } = new();

    public Topic(string title)
    {
        Title = title;
    }
}
