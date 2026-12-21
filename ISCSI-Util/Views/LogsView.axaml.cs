using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using ISCSI_Util.Helpers;
using ISCSI_Util.Services;

namespace ISCSI_Util.Views
{
    public partial class LogsView : UserControl
    {
        // El journal puede crecer mucho: leerlo y esperar a journalctl en el
        // hilo de UI congelaba la ventana al abrir la pestaña o al refrescar.
        private int _loadGeneration;

        public LogsView()
        {
            InitializeComponent();
            _ = LoadLogAsync();

            BtnRefresh.Click += async (_, _) => await LoadLogAsync();

            // ============================================================
            //  ABRE EL ARCHIVO DE LOG O EL JOURNAL EN MODO GRÁFICO
            // ============================================================
            BtnCopy.Click += OnCopy;
        }

        private async void OnCopy(object? sender, RoutedEventArgs e)
        {
            string appLog = Path.Combine(ConfigManager.LogPath, "iscsi-util.log");

            if (File.Exists(appLog))
            {
                // Abrir el archivo con el editor predeterminado del sistema.
                OpenExternally(appLog);
                return;
            }

            // Si no existe el log del programa, volcamos journalctl a un
            // archivo temporal y lo abrimos en el editor predeterminado.
            try
            {
                string tempLog = Path.Combine(Path.GetTempPath(), "iscsi-system.log");

                await Task.Run(async () =>
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "bash",
                        Arguments = $"-c \"journalctl -u iscsid --no-pager -n 200 > '{tempLog}'\"",
                        UseShellExecute = false
                    };

                    using var process = Process.Start(psi);
                    if (process is not null)
                    {
                        await process.WaitForExitAsync();
                    }
                });

                if (File.Exists(tempLog))
                {
                    OpenExternally(tempLog);
                }
            }
            catch
            {
                // Fallback por si falla el volcado.
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "xterm",
                        Arguments = "-e \"journalctl -u iscsid | less\"",
                        UseShellExecute = true
                    });
                }
                catch
                {
                    // Sin terminal gráfico no hay nada más que hacer.
                }
            }
        }

        private static void OpenExternally(string path) =>
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });

        // ============================================================
        //  CARGAR LOG (PRIMERO LOG DEL PROGRAMA, LUEGO JOURNAL)
        // ============================================================
        private async Task LoadLogAsync()
        {
            int generation = Interlocked.Increment(ref _loadGeneration);

            try
            {
                // La lectura del archivo y el journal van en un worker; las
                // asignaciones a LogText se hacen en la continuación de UI.
                string appLog = Path.Combine(ConfigManager.LogPath, "iscsi-util.log");
                string? content = await LogReader.ReadApplicationLogAsync(appLog);

                if (generation != _loadGeneration)
                    return;

                if (!string.IsNullOrWhiteSpace(content))
                {
                    LogText.Text = content;
                    return;
                }

                string output = await LogReader.ReadSystemLogAsync();

                if (generation != _loadGeneration)
                    return;

                if (string.IsNullOrWhiteSpace(output))
                {
                    LogText.Text = "No log entries found for iscsid.";
                    return;
                }

                var filtered = LogReader.FilterUsefulLines(output);

                LogText.Text = string.IsNullOrWhiteSpace(filtered)
                    ? "No relevant iSCSI events found."
                    : filtered;
            }
            catch
            {
                if (generation == _loadGeneration)
                    LogText.Text = "Unable to read application logs.";
            }
        }

    }
}
