using System.Windows;

namespace di.proyecto.clase._2026.Servicios.Interfaces
{
    /// <summary>
    /// Define métodos para visualizar ventanas modales y recibir resultados.
    /// </summary>
    public interface IDialogoServicio
    {
        /// <summary>
        /// Se trata de una interfaz genérica que recibe una clase asociada a una ventana modal
        /// o diálogo y la muestra en pantalla con el método Show
        /// </summary>
        /// <typeparam name="TDialog">Clase asociada al diálogo</typeparam>
        /// <returns>Un boolean que nos indica si se ha cerrado con el botó de aceptar o guardar,
        /// en este caso será true, o bien se ha cerrado o se ha utilizado el botón de cancelar, 
        /// en cuyo caso devolverá false</returns>
        bool? Show<TDialog>()
            where TDialog : Window;
        /// <summary>
        /// Método sobrecargado que muestra la ventana que se pasa como parámetro y devuelve un resultado.
        /// Se suele utilizar si tenemos que seleccionar un objeto o lista de objetos en el 
        /// diálogo que luego utilizamos en la pantalla principal.
        /// </summary>
        /// <typeparam name="TDialog">Clase asociada al dialogo a mostrar</typeparam>
        /// <typeparam name="TResult">Clase o enumeración asociadad al resultado del diálogo</typeparam>
        /// <returns>Resultado del diálogo</returns>
        DialogoRespuesta<TResult> Show<TDialog, TResult>()
            where TDialog : Window, IDialogo<TResult>;
    }
}
