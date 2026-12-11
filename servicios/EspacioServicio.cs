using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;

namespace di.proyecto.clase._2026.Servicios
{
    public class EspacioServicio : ServicioGenerico<Espacio>
    {
        public EspacioServicio(IGenericRepository<Espacio> repositorio)
            : base(repositorio)
        {
        }
    }
}
