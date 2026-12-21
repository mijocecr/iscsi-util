using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ISCSI_Util.Helpers;

namespace ISCSI_Util.Views;

/// <summary>
/// Read-only information window. It performs no probes, needs no privileges
/// and never changes settings or targets.
/// </summary>
public partial class AboutDialog : Window
{
    public AboutDialog()
    {
        InitializeComponent();

        VersionText.Text = $"Version {AppInfo.Version}";
        RuntimeText.Text = RuntimeInformation.FrameworkDescription;
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
