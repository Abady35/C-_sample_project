using Avalonia.Controls;
using Avalonia.Interactivity;
using EksiSozlukClone.Models;
using EksiSozlukClone.ViewModels;

namespace EksiSozlukClone;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow() : this(new User("sozluk_admin", UserRole.Admin)) { }

    public MainWindow(User currentUser)
    {
        InitializeComponent();
        _viewModel = new MainViewModel(currentUser);
        DataContext = _viewModel;
    }

    private void OnToggleRoleClick(object? sender, RoutedEventArgs e) => _viewModel.ToggleRole();

    private void OnAddTopicClick(object? sender, RoutedEventArgs e) => _viewModel.AddTopic();

    private void OnAddEntryClick(object? sender, RoutedEventArgs e) => _viewModel.AddEntry();

    private void OnDeleteEntryClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Entry entry })
        {
            _viewModel.DeleteEntry(entry);
        }
    }
}
