using System;
using Avalonia.Threading;
using ISCSI_Util.Views;

namespace ISCSI_Util.Services;

/// <summary>
/// Muestra un único diálogo de carga compartido por todas las operaciones.
///
/// El diálogo se mantiene abierto mientras haya al menos un scope activo.
/// Antes se cerraba al terminar la primera operación, aunque otra siguiera
/// en curso, y eso daba la sensación de que la ventana "parpadeaba" o se
/// quedaba colgada.
/// </summary>
public static class LoadingService
{
    private static readonly object Sync = new();
    private static LoadingDialog? _dialog;
    private static int _references;

    public static IDisposable Show(string message)
    {
        lock (Sync)
        {
            _references++;
        }

        OnUiThread(() =>
        {
            lock (Sync)
            {
                if (_dialog == null)
                {
                    _dialog = new LoadingDialog(message);
                    _dialog.Show();
                }

                _dialog.SetMessage(message);
            }
        });

        return new LoadingScope(Release);
    }

    /// <summary>
    /// Actualiza el texto del diálogo activo sin abrir otro. Si no hay ningún
    /// scope en curso, no hace nada.
    /// </summary>
    public static void SetMessage(string message) =>
        OnUiThread(() =>
        {
            lock (Sync)
            {
                _dialog?.SetMessage(message);
            }
        });

    private static void Release() =>
        OnUiThread(() =>
        {
            lock (Sync)
            {
                if (_references > 0)
                    _references--;

                if (_references > 0)
                    return;

                _dialog?.Close();
                _dialog = null;
            }
        });

    /// <summary>
    /// Crear, mostrar y mutar ventanas solo es seguro en el dispatcher de
    /// Avalonia. Los llamadores pueden estar en un worker; centralizarlo aquí
    /// evita que un futuro ConfigureAwait(false) mute controles fuera de la UI.
    /// </summary>
    private static void OnUiThread(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
            return;
        }

        Dispatcher.UIThread.InvokeAsync(action).GetAwaiter().GetResult();
    }
}
