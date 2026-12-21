using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ISCSI_Util.Views;

public partial class StartupWindow : Window
{
    public StartupWindow()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
