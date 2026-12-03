using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios.Interfaces;

namespace di.proyecto.clase._2026.Servicios
{
    public class ModeloArticuloServicio
        : ServicioGenerico<Modeloarticulo>, IModeloArticuloServicio
    {
        private readonly IModeloArticuloRepositorio _modeloArticuloRepositorio;
        private readonly IGenericRepository<Tipoarticulo> _tipoArticuloRepositorio;

        public ModeloArticuloServicio(
            IModeloArticuloRepositorio modeloArticuloRepositorio,
            IGenericRepository<Tipoarticulo> tipoArticuloRepositorio)
            : base(modeloArticuloRepositorio)
        {
            _modeloArticuloRepositorio = modeloArticuloRepositorio
                ?? throw new ArgumentNullException(nameof(modeloArticuloRepositorio));
            _tipoArticuloRepositorio = tipoArticuloRepositorio
                ?? throw new ArgumentNullException(nameof(tipoArticuloRepositorio));
        }

        public Task<List<Tipoarticulo>> ObtenerTiposAsync(
            CancellationToken cancellationToken = default)
        {
            return _tipoArticuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public async Task<Modeloarticulo> CrearModeloArticuloAsync(
            Modeloarticulo modelo,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(modelo);

            Add(modelo);
            await SaveChangesAsync(cancellationToken);

            return modelo;
        }

        public Task<List<Modeloarticulo>> ObtenerModelosPorTipo(int tipo,
            CancellationToken cancellationToken = default)
        {
            return ListAsync(m => m.Tipo == tipo, cancellationToken: cancellationToken);
        }
    }
}
