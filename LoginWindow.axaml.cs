using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using EksiSozlukClone.Models;

namespace EksiSozlukClone;

public partial class LoginWindow : Window
{
    // Giriş başarılı olduğunda oturum açan kullanıcıyı bildiren olay
    public event Action<User>? LoginSucceeded;

    public LoginWindow()
    {
        InitializeComponent();
    }

    private void OnLoginClick(object? sender, RoutedEventArgs e)
    {
        var username = UsernameBox.Text?.Trim() ?? string.Empty;
        var password = PasswordBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ErrorText.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
            ErrorText.IsVisible = true;
            return;
        }

        // Basit rol doğrulaması: admin/1234 Admin rozeti alır, diğerleri Kullanıcı rozeti alır
        var role = (username == "admin" && password == "1234") ? UserRole.Admin : UserRole.User;
        LoginSucceeded?.Invoke(new User(username, role));
    }
}
