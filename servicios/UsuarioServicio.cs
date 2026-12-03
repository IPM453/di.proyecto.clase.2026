using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios.Interfaces;
using Microsoft.EntityFrameworkCore.Internal;
using MySql.Data.MySqlClient;
using System.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace di.proyecto.clase._2026.Servicios
{
    public class UsuarioServicio : ServicioGenerico<Usuario>, IUsuarioServicio
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        public UsuarioServicio(IUsuarioRepositorio usuarioRepositorio)
            : base(usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio ?? throw new ArgumentNullException(nameof(usuarioRepositorio));
        }

        public async Task<Usuario?> LoginAsync(string username, string password)
        {
            var usuario = await _usuarioRepositorio.GetUsuarioByUserNameAsync(username);
            if (usuario != null && usuario.Password != password)
            {
                usuario = null;
            }
            return usuario;
        }

        public async Task<bool> UsuarioUnicoAsync(string username,CancellationToken cancellationToken = default)
        {
            var usuario = await _usuarioRepositorio.GetUsuarioByUserNameAsync(username, cancellationToken);
            return usuario == null;
        }
    }
}
