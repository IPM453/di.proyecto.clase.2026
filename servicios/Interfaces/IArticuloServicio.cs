using di.proyecto.clase._2026.Modelos;

namespace di.proyecto.clase._2026.Servicios.Interfaces
{
    public interface IArticuloServicio : IServicioGenerico<Articulo>
    {
        Task<List<Modeloarticulo>> ObtenerModelosAsync(
            CancellationToken cancellationToken = default);

        Task<Articulo> CrearArticuloAsync(
            Articulo articulo,
            CancellationToken cancellationToken = default);
    }
}
