using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ISCSI_Util.Helpers;

/// <summary>
/// Reads application and system logs off the UI thread. journalctl can stay
/// busy for seconds with a large journal, so no caller may run these methods
/// synchronously on a dispatcher thread.
/// </summary>
internal static class LogReader
{
    internal static Task<string?> ReadApplicationLogAsync(string logPath) =>
        Task.Run(() => File.Exists(logPath) ? File.ReadAllText(logPath) : null);

    /// <summary>
    /// The optional reader is a test seam: it lets a test supply a slow
    /// operation without touching the host's journal.
    /// </summary>
    internal static Task<string> ReadSystemLogAsync(Func<Task<string>>? reader = null) =>
        Task.Run(reader ?? ReadSystemLogCoreAsync);

    private static async Task<string> ReadSystemLogCoreAsync()
    {
        var psi = new ProcessStartInfo
        {
            FileName = "bash",
            Arguments = "-c \"journalctl -u iscsid --no-pager --output=short\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        using var process = Process.Start(psi);
        if (process is null)
            return string.Empty;

        // Leer ambos streams en paralelo evita que un stderr lleno bloquee al
        // proceso mientras esperamos stdout.
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        await Task.WhenAll(stdout, stderr);
        await process.WaitForExitAsync();

        return stdout.Result;
    }

    internal static string FilterUsefulLines(string log)
    {
        var result = new List<string>();

        foreach (var line in log.Split('\n'))
        {
            string l = line.ToLowerInvariant();

            if (l.Contains("error") || l.Contains("failed") || l.Contains("authentication") ||
                l.Contains("warn") || l.Contains("login") || l.Contains("logout") ||
                Regex.IsMatch(l, @"sd[a-z]\d?") || l.Contains("scsi") ||
                l.Contains("transport") || l.Contains("connection") || l.Contains("timeout"))
            {
                result.Add(line);
            }
        }

        return string.Join("\n", result);
    }
}
