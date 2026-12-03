using di.proyecto.clase._2026.Servicios.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace di.proyecto.clase._2026.Servicios
{
    /// <summary>
    /// Proporciona métodos para mostrar ventanas y recoger sus respuestas
    /// mediante inyección de dependencias.
    /// </summary>
    /// <remarks>
    /// Esta clase implementa la interfaz IDialogService utiliza IServiceProvider
    /// para resolver las dependencias.</remarks>
    public sealed class DialogoServicio : IDialogoServicio
    {
        private readonly IServiceProvider _serviceProvider;

        public DialogoServicio(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider
                ?? throw new ArgumentNullException(nameof(serviceProvider));
        }
        /// <summary>
        /// Muestra la ventana que se pasa como parámetro
        /// </summary>
        /// <typeparam name="TDialog">Ventana a mostrar</typeparam>
        /// <returns></returns>
        public bool? Show<TDialog>()
            where TDialog : Window
        {
            TDialog dialogo = _serviceProvider.GetRequiredService<TDialog>();
            // Establece como propietario la ventana activa o, si no existe,
            // la ventana principal de la aplicación.
            dialogo.Owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(window => window.IsActive)
                ?? Application.Current.MainWindow;

            return dialogo.ShowDialog();
        }
        /// <summary>
        /// Muestra la ventana que se pasa como parámetro y devuelve un resultado
        /// </summary>
        /// <typeparam name="TDialog">Ventana a mostrar</typeparam>
        /// <typeparam name="TResult">Resultado del diálogo</typeparam>
        /// <returns></returns>
        public DialogoRespuesta<TResult> Show<TDialog, TResult>()
            where TDialog : Window, IDialogo<TResult>
        {
            TDialog dialogo = _serviceProvider.GetRequiredService<TDialog>();
            dialogo.Owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(window => window.IsActive)
                ?? Application.Current.MainWindow;

            bool accepted = dialogo.ShowDialog() == true;

            return new DialogoRespuesta<TResult>(
                accepted,
                accepted ? dialogo.Result : default);
        }
    }
}
