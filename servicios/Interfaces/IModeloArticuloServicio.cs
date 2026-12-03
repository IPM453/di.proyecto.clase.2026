using di.proyecto.clase._2026.Modelos;

namespace di.proyecto.clase._2026.Servicios.Interfaces
{
    public interface IModeloArticuloServicio : IServicioGenerico<Modeloarticulo>
    {
        Task<List<Tipoarticulo>> ObtenerTiposAsync(
            CancellationToken cancellationToken = default);

        Task<List<Modeloarticulo>> ObtenerModelosPorTipo(int tipo,
            CancellationToken cancellationToken = default);

        Task<Modeloarticulo> CrearModeloArticuloAsync(
            Modeloarticulo modelo,
            CancellationToken cancellationToken = default);
    }
}
