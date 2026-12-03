namespace di.proyecto.clase._2026.Servicios.Interfaces
{
    /// <summary>
    /// Representa el resultado de un dialogo, indicando si ha finalizado correctamente 
    /// al apretar el botón de aceptar o guardar y proporcionando los datos asociados a la respuesta del diálogo
    /// </summary>
    /// <typeparam name="TResult">El tipo de dato asociado a la respuesta.</typeparam>
    public sealed class DialogoRespuesta<TResult>
    {
        /// <summary>
        /// Constructor de la clase
        /// </summary>
        /// <param name="accepted">Propiedad que indica si ha finalizado</param>
        /// <param name="data">Dato asociado a la respuesta</param>
        public DialogoRespuesta(bool accepted, TResult? data)
        {
            Accepted = accepted;
            Data = data;
        }
        /// <summary>
        /// Propiedad que indica si ha finalizado correctamente
        /// </summary>
        public bool Accepted { get; }
        /// <summary>
        /// Dato asociado al resultado del diálogo
        /// </summary>
        public TResult? Data { get; }
    }
}
