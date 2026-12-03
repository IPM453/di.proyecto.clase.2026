using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios.Interfaces;

namespace di.proyecto.clase._2026.Servicios
{
    public class ArticuloServicio
        : ServicioGenerico<Articulo>, IArticuloServicio
    {
        private readonly IArticuloRepositorio _articuloRepositorio;
        private readonly IModeloArticuloRepositorio _modeloArticuloRepositorio;

        public ArticuloServicio(
            IArticuloRepositorio articuloRepositorio,
            IModeloArticuloRepositorio modeloArticuloRepositorio)
            : base(articuloRepositorio)
        {
            _articuloRepositorio = articuloRepositorio
                ?? throw new ArgumentNullException(nameof(articuloRepositorio));
            _modeloArticuloRepositorio = modeloArticuloRepositorio
                ?? throw new ArgumentNullException(nameof(modeloArticuloRepositorio));
        }

        public Task<List<Modeloarticulo>> ObtenerModelosAsync(
            CancellationToken cancellationToken = default)
        {
            return _modeloArticuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public Task<List<Articulo>> ObtenerArticulosAsync(
            CancellationToken cancellationToken = default)
        {
            return _articuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public async Task<Articulo> CrearArticuloAsync(
            Articulo articulo,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(articulo);

            Add(articulo);
            await SaveChangesAsync(cancellationToken);

            return articulo;
        }
    }
}
