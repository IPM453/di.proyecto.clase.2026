using di.proyecto.clase._2026.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace di.proyecto.clase._2026.Datos.Repositorios
{
    public class ModeloArticuloRepositorio : GenericRepository<Modeloarticulo>, IModeloArticuloRepositorio
    {
        public ModeloArticuloRepositorio(IDbContextFactory<DiinventarioexamenContext> contextFactory, ILogger<GenericRepository<Modeloarticulo>> logger) : base(contextFactory, logger)
        {

        }
    }
}
