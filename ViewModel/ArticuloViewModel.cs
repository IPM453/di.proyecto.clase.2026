using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace di.proyecto.clase._2026.ViewModel
{
    public class ArticuloViewModel : ValidatableViewModel
    {
        #region Propiedades privadas
        // Solo servicios: ninguno de estos campos es un repositorio
        private readonly ArticuloServicio _articuloServicio;
        private readonly ModeloArticuloServicio _modeloServicio;
        private readonly EspacioServicio _espacioServicio;
        private readonly DepartamentoServicio _departamentoServicio;
        private readonly UsuarioServicio _usuarioServicio;

        private int? _idArticulo;
        private string? _numserie;
        private string? _estado;
        private DateTime? _fechaAlta;
        private Usuario? _usuarioAlta;
        private Modeloarticulo? _modeloArticulo;
        private Departamento? _departamento;
        private Espacio? _espacio;
        private int? _dentrode;
        private string? _observaciones;

        private List<Modeloarticulo> _modelosArticulos;
        private List<Departamento> _departamentos;
        private List<Espacio> _espacios;
        private List<Usuario> _usuarios;
        private List<Articulo> _articulos;
        #endregion



        #region Propiedades públicas
        public int? IdArticulo
        {
            get => _idArticulo;
            set => SetProperty(ref _idArticulo, value);
        }

        public string? Numserie
        {
            get => _numserie;
            set => SetProperty(ref _numserie, value);
        }

        public string? Estado
        {
            get => _estado;
            set => SetProperty(ref _estado, value);
        }

        public DateTime? FechaAlta
        {
            get => _fechaAlta;
            set => SetProperty(ref _fechaAlta, value);
        }

        public Usuario? UsuarioSeleccionado
        {
            get => _usuarioAlta;
            set => SetProperty(ref _usuarioAlta, value);
        }

        public Modeloarticulo? ModeloArticuloSeleccionado
        {
            get => _modeloArticulo;
            set => SetProperty(ref _modeloArticulo, value);
        }

        public Departamento? DepartamentoSeleccionado
        {
            get => _departamento;
            set => SetProperty(ref _departamento, value);
        }

        public Espacio? EspacioSeleccionado
        {
            get => _espacio;
            set => SetProperty(ref _espacio, value);
        }

        public int? Dentrode
        {
            get => _dentrode;
            set => SetProperty(ref _dentrode, value);
        }

        public string? Observaciones
        {
            get => _observaciones;
            set => SetProperty(ref _observaciones, value);
        }

        public List<Modeloarticulo> ModelosArticulos
        {
            get => _modelosArticulos;
            set => SetProperty(ref _modelosArticulos, value);
        }

        public List<Usuario> Usuarios
        {
            get => _usuarios;
            set => SetProperty(ref _usuarios, value);
        }

        public List<Departamento> Departamentos
        {
            get => _departamentos;
            set => SetProperty(ref _departamentos, value);
        }

        public List<Espacio> Espacios
        {
            get => _espacios;
            set => SetProperty(ref _espacios, value);
        }

        public List<Articulo> Articulos
        {
            get => _articulos;
            set => SetProperty(ref _articulos, value);
        }
        #endregion



        #region Constructor e Inicializa
        public ArticuloViewModel(
            ArticuloServicio articuloServicio,
            ModeloArticuloServicio modeloServicio,
            EspacioServicio espacioServicio,
            DepartamentoServicio departamentoServicio,
            UsuarioServicio usuarioServicio)
        {
            _articuloServicio = articuloServicio
                ?? throw new ArgumentNullException(nameof(articuloServicio));
            _modeloServicio = modeloServicio
                ?? throw new ArgumentNullException(nameof(modeloServicio));
            _espacioServicio = espacioServicio
                ?? throw new ArgumentNullException(nameof(espacioServicio));
            _departamentoServicio = departamentoServicio
                ?? throw new ArgumentNullException(nameof(departamentoServicio));
            _usuarioServicio = usuarioServicio
                ?? throw new ArgumentNullException(nameof(usuarioServicio));

            _modelosArticulos = new List<Modeloarticulo>();
            _usuarios = new List<Usuario>();
            _departamentos = new List<Departamento>();
            _espacios = new List<Espacio>();
            _articulos = new List<Articulo>();
        }

        public async Task InicializaASync()
        {
            // ListAsync() viene heredado de ServicioGenerico: sin filtro devuelve todos los registros
            Articulos = await _articuloServicio.ObtenerArticulosAsync();
            ModelosArticulos = await _modeloServicio.ListAsync();
            Espacios = await _espacioServicio.ListAsync();
            Departamentos = await _departamentoServicio.ListAsync();
            Usuarios = await _usuarioServicio.ListAsync();
        }
        #endregion



        #region Métodos públicos
        public async Task<bool> GuardarArticuloAsync()
        {
            ValidateAll();
            if (HasErrors)
            {
                MessageBox.Show("Hay errores de validación. Por favor, corríjalos antes de guardar.",
                    "Error de validación", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Sin repositorio: se calcula el siguiente id a partir de los artículos
            // que devuelve el servicio (se recargan para tener el dato actualizado).
            List<Articulo> articulos = await _articuloServicio.ObtenerArticulosAsync();
            int ultimoId = articulos.Count == 0 ? 0 : articulos.Max(a => a.Idarticulo);

            Articulo articulo = new Articulo()
            {
                Idarticulo = ultimoId + 1,
                Numserie = Numserie,
                Estado = Estado,
                Fechaalta = FechaAlta ?? DateTime.Today,
                Usuarioalta = UsuarioSeleccionado?.Idusuario,
                Modelo = ModeloArticuloSeleccionado!.Idmodeloarticulo,
                Departamento = DepartamentoSeleccionado?.Iddepartamento,
                Espacio = EspacioSeleccionado!.Idespacio,
                Dentrode = Dentrode,
                Observaciones = Observaciones
            };

            // Add + SaveChangesAsync en una sola llamada del servicio
            await _articuloServicio.CrearArticuloAsync(articulo);
            return true;
        }
        #endregion
    }
}