using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using ISCSI_Util.Helpers;
using ISCSI_Util.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISCSI_Util.Views;

public partial class ConfigWindow : Window
{
    private bool _cleaningGhosts;

    /// <summary>True si la limpieza eliminó al menos un registro fantasma.</summary>
    public bool GhostCleanupPerformed { get; private set; }

    public ConfigWindow()
    {
        InitializeComponent();

        // ============================
        // CARGAR CONFIGURACIÓN
        // ============================
        LoadConfig();

        BtnBrowseMount.Click += OnBrowseMount;
        BtnBrowseLog.Click += OnBrowseLog;
        BtnCleanGhosts.Click += OnCleanGhosts;
        BtnAbout.Click += OnAbout;
        BtnSave.Click += OnSave;
        BtnCancel.Click += (_, _) => Close(false);
    }

    private void LoadConfig()
    {
        // Seleccionar el permiso actual en el ComboBox
        if (PermCombo.Items is not null)
        {
            foreach (var element in PermCombo.Items)
            {
                if (element is ComboBoxItem item &&
                    item.Tag?.ToString() == ConfigManager.DefaultPermissions.ToString())
                {
                    PermCombo.SelectedItem = item;
                    break;
                }
            }
        }

        MountBaseBox.Text = ConfigManager.MountBasePath;
        LogPathBox.Text = ConfigManager.LogPath;
        VerboseCheck.IsChecked = ConfigManager.Verbose;
    }

    private async void OnBrowseMount(object? sender, RoutedEventArgs e)
    {
        var result = await PickFolderAsync("Select mount base path");
        if (!string.IsNullOrWhiteSpace(result))
            MountBaseBox.Text = result;
    }

    private async void OnBrowseLog(object? sender, RoutedEventArgs e)
    {
        var result = await PickFolderAsync("Select log path");
        if (!string.IsNullOrWhiteSpace(result))
            LogPathBox.Text = result;
    }

    private async void OnAbout(object? sender, RoutedEventArgs e)
    {
        // Read-only window: opening it must not change or close the settings.
        await new AboutDialog().ShowDialog(this);
    }

    private async Task<string?> PickFolderAsync(string title)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = title,
            AllowMultiple = false
        });

        return folders.Count > 0 ? folders[0].Path.LocalPath : null;
    }

    // ============================================================
    // LIMPIEZA DE TARGETS FANTASMA
    // ============================================================

    private async void OnCleanGhosts(object? sender, RoutedEventArgs e)
    {
        if (_cleaningGhosts)
            return;

        _cleaningGhosts = true;
        BtnCleanGhosts.IsEnabled = false;
        var previousContent = BtnCleanGhosts.Content;
        BtnCleanGhosts.Content = "Scanning…";

        try
        {
            IscsiGhostCleaner.ScanResult scan;

            try
            {
                var progress = new Progress<string>(message =>
                    Avalonia.Threading.Dispatcher.UIThread.Post(
                        () => LoadingService.SetMessage(message)));

                using (LoadingService.Show("Scanning for ghost targets…"))
                {
                    scan = await SystemOperationLock.RunAsync(
                        () => IscsiGhostCleaner.ScanAsync(progress));
                }
            }
            catch (Exception ex)
            {
                LogService.Error($"[CONFIG] Ghost scan failed: {ex.Message}");
                await ShowMessageAsync("Ghost target scan", $"Scan failed:\n{ex.Message}");
                return;
            }

            if (!scan.HasAny)
            {
                await ShowMessageAsync(
                    "Ghost target scan",
                    $"No ghost targets found.\n\n" +
                    $"Checked {scan.NodeCount} node record(s) and {scan.SessionCount} active session(s); " +
                    $"all of them match the targets currently exported by their portals.");
                return;
            }

            var selection = await ConfirmRemovalAsync(scan);
            if (selection == null || selection.Count == 0)
                return;

            BtnCleanGhosts.Content = "Removing…";

            IscsiGhostCleaner.CleanResult result;

            try
            {
                var progress = new Progress<string>(message =>
                    Avalonia.Threading.Dispatcher.UIThread.Post(
                        () => LoadingService.SetMessage(message)));

                using (LoadingService.Show("Removing ghost targets…"))
                {
                    result = await SystemOperationLock.RunAsync(
                        () => IscsiGhostCleaner.CleanAsync(selection, progress));
                }
            }
            catch (Exception ex)
            {
                LogService.Error($"[CONFIG] Ghost removal failed: {ex.Message}");
                await ShowMessageAsync("Ghost target removal", $"Removal failed:\n{ex.Message}");
                return;
            }

            LogService.Write(
                $"[CONFIG] Ghost cleanup finished: removed={result.Removed.Count}, " +
                $"skippedMounted={result.SkippedMounted.Count}, failed={result.Failed.Count}");

            if (result.Removed.Count > 0)
                GhostCleanupPerformed = true;

            await ShowMessageAsync("Ghost target removal", BuildSummary(result));
        }
        finally
        {
            BtnCleanGhosts.Content = previousContent;
            BtnCleanGhosts.IsEnabled = true;
            _cleaningGhosts = false;
        }
    }

    private async Task<List<IscsiGhostCleaner.GhostTarget>?> ConfirmRemovalAsync(
        IscsiGhostCleaner.ScanResult scan)
    {
        var dialog = new Window
        {
            Width = 580,
            Height = 440,
            Title = "Remove ghost targets",
            CanResize = true,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var panel = new StackPanel
        {
            Margin = new Thickness(18),
            Spacing = 10
        };

        var summary = new TextBlock
        {
            Text = $"The following node records will be deleted. Their sessions are logged out first; " +
                   $"targets with mounted volumes are skipped.\n\n" +
                   $"Confirmed ghosts: {scan.Confirmed.Count}    " +
                   $"Records on unreachable portals: {scan.Unreachable.Count}",
            TextWrapping = TextWrapping.Wrap
        };
        panel.Children.Add(summary);

        // Lista de tarjetas: nombre corto en grande e IQN completo en texto
        // pequeño con wrap. El scroll horizontal queda desactivado para que
        // ningún IQN largo obligue a desplazarse lateralmente.
        var listContent = new StackPanel { Spacing = 8 };
        var list = new ScrollViewer
        {
            Height = 230,
            Content = listContent,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        panel.Children.Add(list);

        CheckBox? includeUnreachable = null;

        if (scan.Unreachable.Count > 0)
        {
            includeUnreachable = new CheckBox
            {
                Content = new TextBlock
                {
                    Text = $"Also remove {scan.Unreachable.Count} record(s) from unreachable " +
                           $"portal(s): {string.Join(", ", scan.UnreachablePortals)}",
                    TextWrapping = TextWrapping.Wrap
                },
                IsChecked = false
            };
            panel.Children.Add(includeUnreachable);
        }

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8
        };

        var cancel = new Button
        {
            Content = "Cancel",
            Width = 100,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Classes = { "SteamButton" }
        };

        var remove = new Button
        {
            Content = "Remove",
            Width = 110,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Background = new SolidColorBrush(Color.Parse("#3A1518")),
            BorderBrush = new SolidColorBrush(Color.Parse("#D9534F")),
            BorderThickness = new Thickness(2),
            Foreground = new SolidColorBrush(Color.Parse("#FF9A95"))
        };

        List<IscsiGhostCleaner.GhostTarget> Selected() =>
            scan.Confirmed
                .Concat(includeUnreachable?.IsChecked == true ? scan.Unreachable : Enumerable.Empty<IscsiGhostCleaner.GhostTarget>())
                .ToList();

        void RefreshList()
        {
            listContent.Children.Clear();

            if (scan.Confirmed.Count > 0)
            {
                listContent.Children.Add(
                    SectionHeader("Confirmed ghosts (the portal no longer exports them):"));
                foreach (var ghost in scan.Confirmed)
                    listContent.Children.Add(CreateGhostCard(ghost));
            }

            if (includeUnreachable?.IsChecked == true && scan.Unreachable.Count > 0)
            {
                listContent.Children.Add(
                    SectionHeader("Unreachable portals (the portal did not respond):"));
                foreach (var ghost in scan.Unreachable)
                    listContent.Children.Add(CreateGhostCard(ghost));
            }

            remove.IsEnabled = Selected().Count > 0;
        }

        remove.Click += (_, _) => dialog.Close(Selected());
        cancel.Click += (_, _) => dialog.Close(null);

        if (includeUnreachable != null)
            includeUnreachable.IsCheckedChanged += (_, _) => RefreshList();

        buttons.Children.Add(cancel);
        buttons.Children.Add(remove);
        panel.Children.Add(buttons);
        dialog.Content = panel;

        RefreshList();

        return await dialog.ShowDialog<List<IscsiGhostCleaner.GhostTarget>?>(this);
    }

    private static TextBlock SectionHeader(string text) => new()
    {
        Text = text,
        FontWeight = FontWeight.Bold,
        TextWrapping = TextWrapping.Wrap,
        Foreground = ThemeBrush("SteamText", "#C7D5E0")
    };

    // Tarjeta compacta: el mismo nombre abreviado que usan las tarjetas de
    // sesiones/targets, el IQN completo en texto más pequeño y los detalles en
    // una línea que también hace wrap. Así no aparece scroll horizontal.
    private static Border CreateGhostCard(IscsiGhostCleaner.GhostTarget ghost)
    {
        var textBrush = ThemeBrush("SteamText", "#C7D5E0");

        var card = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#151E28")),
            BorderBrush = ThemeBrush("SteamBorder", "#0F141A"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(10, 8),
            HorizontalAlignment = HorizontalAlignment.Stretch
        };

        var stack = new StackPanel { Spacing = 3 };

        stack.Children.Add(new TextBlock
        {
            Text = ShortIqn(ghost.Iqn),
            FontSize = 13,
            FontWeight = FontWeight.Bold,
            TextWrapping = TextWrapping.Wrap,
            Foreground = textBrush
        });

        stack.Children.Add(new TextBlock
        {
            Text = ghost.Iqn,
            FontSize = 10,
            FontFamily = new FontFamily("monospace"),
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.75,
            Foreground = textBrush
        });

        var details = new List<string> { ghost.Portal };
        if (ghost.Connected)
            details.Add("connected");
        if (ghost.Mounted)
            details.Add("mounted, will be skipped");
        if (ghost.PortalUnreachable)
            details.Add("portal unreachable");

        stack.Children.Add(new TextBlock
        {
            Text = string.Join("  ·  ", details),
            FontSize = 11,
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.7,
            Foreground = textBrush
        });

        card.Child = stack;
        return card;
    }

    // Coincide con SessionsView.ShortIqn y TargetsView.GetTargetDisplayName:
    // el nombre después del último ':'.
    internal static string ShortIqn(string? iqn)
    {
        if (string.IsNullOrEmpty(iqn))
            return "";

        var colonIndex = iqn.LastIndexOf(':');
        return colonIndex >= 0 && colonIndex < iqn.Length - 1
            ? iqn[(colonIndex + 1)..]
            : iqn;
    }

    private static IBrush ThemeBrush(string key, string fallbackHex)
    {
        if (Application.Current?.TryGetResource(
                key, Application.Current.ActualThemeVariant, out var res) == true &&
            res is IBrush brush)
            return brush;

        return new SolidColorBrush(Color.Parse(fallbackHex));
    }

    private static string BuildSummary(IscsiGhostCleaner.CleanResult result)
    {
        var text = new StringBuilder();

        text.AppendLine($"Removed: {result.Removed.Count}");
        text.AppendLine($"Skipped (mounted): {result.SkippedMounted.Count}");
        text.AppendLine($"Failed: {result.Failed.Count}");

        if (result.Removed.Count > 0)
        {
            text.AppendLine();
            text.AppendLine("Removed:");
            foreach (var ghost in result.Removed)
                text.AppendLine($"  {ghost.Portal}  {ghost.Iqn}");
        }

        if (result.SkippedMounted.Count > 0)
        {
            text.AppendLine();
            text.AppendLine("Skipped because they are still mounted:");
            foreach (var ghost in result.SkippedMounted)
                text.AppendLine($"  {ghost.Portal}  {ghost.Iqn}");
        }

        if (result.Failed.Count > 0)
        {
            text.AppendLine();
            text.AppendLine("Failed:");
            foreach (var failure in result.Failed)
                text.AppendLine($"  {failure.Target.Portal}  {failure.Target.Iqn}  — {failure.Error}");
        }

        return text.ToString().TrimEnd();
    }

    private async Task ShowMessageAsync(string title, string message)
    {
        var dialog = new Window
        {
            Width = 580,
            Height = 360,
            Title = title,
            CanResize = true,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var panel = new StackPanel
        {
            Margin = new Thickness(18),
            Spacing = 12
        };

        var body = new TextBox
        {
            Text = message,
            IsReadOnly = true,
            AcceptsReturn = true,
            FontFamily = new FontFamily("monospace"),
            FontSize = 11,
            TextWrapping = TextWrapping.Wrap
        };
        panel.Children.Add(body);

        var ok = new Button
        {
            Content = "OK",
            Width = 100,
            HorizontalAlignment = HorizontalAlignment.Right,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Classes = { "SteamButton" }
        };
        ok.Click += (_, _) => dialog.Close();
        panel.Children.Add(ok);

        dialog.Content = panel;
        await dialog.ShowDialog(this);
    }

    private void OnSave(object? sender, RoutedEventArgs e)
    {
        // ============================
        // GUARDAR PERMISOS
        // ============================
        if (PermCombo.SelectedItem is ComboBoxItem item &&
            int.TryParse(item.Tag?.ToString(), out int perm))
        {
            ConfigManager.DefaultPermissions = perm;
        }
        else
        {
            // fallback seguro
            ConfigManager.DefaultPermissions = 755;
        }

        // ============================
        // GUARDAR RESTO DE CONFIG
        // ============================
        ConfigManager.MountBasePath = MountBaseBox.Text?.Trim() ?? "";
        ConfigManager.LogPath = LogPathBox.Text?.Trim() ?? "";
        ConfigManager.Verbose = VerboseCheck.IsChecked ?? false;

        ConfigManager.Save();
        Close(true);
    }
}
