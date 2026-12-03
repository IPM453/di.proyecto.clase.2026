using di.proyecto.clase._2026.Modelos;
using System.Linq.Expressions;

namespace di.proyecto.clase._2026.Datos.Repositorios
{
    public interface IArticuloRepositorio : IGenericRepository<Articulo>
    {
        Task<int> ObtenerUltimoIdAsync(
            CancellationToken cancellationToken = default);

        Task<Articulo?> ObtenerPorNumserieYCondicionAsync(
            string numserie,
            Expression<Func<Articulo, bool>> condicion,
            CancellationToken cancellationToken = default);
    }
}
