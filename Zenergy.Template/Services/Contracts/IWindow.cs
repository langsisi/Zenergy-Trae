using System.Windows;

namespace Zenergy.Template.Services.Contracts;

public interface IWindow
{
    event RoutedEventHandler Loaded;

    void Show();
}
