using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;

namespace di.proyecto.clase._2026.Servicios
{
    public class DepartamentoServicio : ServicioGenerico<Departamento>
    {
        public DepartamentoServicio(IGenericRepository<Departamento> repositorio)
            : base(repositorio)
        {
        }
    }
}
