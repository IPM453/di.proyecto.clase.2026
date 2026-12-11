using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace di.proyecto.clase._2026.Servicios
{
    public class ArticuloServicio
        : ServicioGenerico<Articulo>, IArticuloServicio
    {
        private readonly IArticuloRepositorio _articuloRepositorio;
        private readonly IModeloArticuloRepositorio _modeloArticuloRepositorio;
        // Factoría del contexto: ya está registrada en la inyección de dependencias
        // (la usan los repositorios), así que no hay que configurar nada más.
        private readonly IDbContextFactory<DiinventarioexamenContext> _contextFactory;

        public ArticuloServicio(
            IArticuloRepositorio articuloRepositorio,
            IModeloArticuloRepositorio modeloArticuloRepositorio,
            IDbContextFactory<DiinventarioexamenContext> contextFactory)
            : base(articuloRepositorio)
        {
            _articuloRepositorio = articuloRepositorio
                ?? throw new ArgumentNullException(nameof(articuloRepositorio));
            _modeloArticuloRepositorio = modeloArticuloRepositorio
                ?? throw new ArgumentNullException(nameof(modeloArticuloRepositorio));
            _contextFactory = contextFactory
                ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public Task<List<Articulo>> ObtenerArticulosAsync(
            CancellationToken cancellationToken = default)
        {
            return _articuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public Task<List<Modeloarticulo>> ObtenerModelosAsync(
            CancellationToken cancellationToken = default)
        {
            return _modeloArticuloRepositorio.ListAsync(
                cancellationToken: cancellationToken);
        }

        public async Task<List<Departamento>> ObtenerDepartamentosAsync(
            CancellationToken cancellationToken = default)
        {
            await using DiinventarioexamenContext context =
                await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Departamentos
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Espacio>> ObtenerEspaciosAsync(
            CancellationToken cancellationToken = default)
        {
            await using DiinventarioexamenContext context =
                await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Espacios
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Usuario>> ObtenerUsuariosAsync(
            CancellationToken cancellationToken = default)
        {
            await using DiinventarioexamenContext context =
                await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Usuarios
                .AsNoTracking()
                .ToListAsync(cancellationToken);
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