using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace di.proyecto.clase._2026.Datos.Repositorios
{
    public class ArticuloRepositorio : GenericRepository<Articulo>, IArticuloRepositorio
    {
        private readonly IDbContextFactory<DiinventarioexamenContext> _contextFactory;

        public ArticuloRepositorio(
            IDbContextFactory<DiinventarioexamenContext> contextFactory,
            ILogger<GenericRepository<Articulo>> logger)
            : base(contextFactory, logger)
        {
            _contextFactory = contextFactory
                ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<int> ObtenerUltimoIdAsync(
            CancellationToken cancellationToken = default)
        {
            await using DiinventarioexamenContext context =
                await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Articulos
                .Select(articulo => (int?)articulo.Idarticulo)
                .MaxAsync(cancellationToken) ?? 0;
        }

        public async Task<Articulo?> ObtenerPorNumserieYCondicionAsync(
            string numserie,
            Expression<Func<Articulo, bool>> condicion,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(numserie);
            ArgumentNullException.ThrowIfNull(condicion);

            await using DiinventarioexamenContext context =
                await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Articulos
                .AsNoTracking()
                .Where(condicion)
                .FirstOrDefaultAsync(
                    articulo => articulo.Numserie == numserie,
                    cancellationToken);
        }
    }
}
