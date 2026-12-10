using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.Servicios.Interfaces;
using di.proyecto.clase._2026.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace di.proyecto.clase._2026.ViewModel
{
    public class ArticuloViewModel : ValidatableViewModel
    {
        #region Propiedades privadas
        private readonly ArticuloServicio _articuloServicio;
        private readonly ArticuloRepositorio _articuloRepositorio;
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

        private List<Modeloarticulo>? _modelosArticulos;
        private List<Departamento>? _departamentos; 
        private List<Espacio>? _espacios;
        private List<Usuario>? _usuarios;
        private List<Articulo>? _articulos;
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

        public Usuario? UsuarioAlta
        {
            get => _usuarioAlta;
            set => SetProperty(ref _usuarioAlta, value);
        }

        public Modeloarticulo? ModeloArticulo
        {
            get => _modeloArticulo;
            set => SetProperty(ref _modeloArticulo, value);
        }

        public Departamento? Departamento
        {
            get => _departamento;
            set => SetProperty(ref _departamento, value);
        }

        public Espacio? Espacio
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

        public List<Articulo>? Articulos
        {
            get => _articulos;
            set => SetProperty(ref _articulos, value);
        }
        #endregion



        #region Contructor e Inicializa
        public ArticuloViewModel(ArticuloServicio articuloServicio, ArticuloRepositorio articuloRepositorio)
        {
            _articuloServicio = articuloServicio
                ?? throw new ArgumentNullException(nameof(articuloServicio));

            _articuloRepositorio = articuloRepositorio
                ?? throw new ArgumentNullException(nameof(articuloRepositorio));

            _modelosArticulos = new List<Modeloarticulo>();
            _usuarios = new List<Usuario>();
            _departamentos = new List<Departamento>();
            _espacios = new List<Espacio>();
            _articulos = new List<Articulo>();
        }

        public async Task InicializaASync()
        {
            Articulos = await _articuloServicio.ObtenerArticulosAsync();
        }
        #endregion



        #region Métodos públicos
        public async Task GuardarArticuloAsync()
        {
            ValidateAll();
            if (!HasErrors)
            {
                int ultimoId = await _articuloRepositorio.ObtenerUltimoIdAsync();
                Articulo articulo = new Articulo()
                {
                    Idarticulo = ultimoId + 1,
                    Numserie = Numserie,
                    Estado = Estado,
                    Fechaalta = FechaAlta ?? DateTime.Today,   // la columna es "date", sin hora
                    Usuarioalta = UsuarioAlta?.Idusuario,
                    Modelo = ModeloArticulo!.Idmodeloarticulo,   // int obligatorio
                    Departamento = Departamento?.Iddepartamento,
                    Espacio = Espacio!.Idespacio,                 // int obligatorio
                    Dentrode = Dentrode,
                    Observaciones = Observaciones
                };
                _articuloServicio.Add(articulo);
                await _articuloServicio.SaveChangesAsync();
            }
            else
            {
                MessageBox.Show("Hay errores de validación. Por favor, corríjalos antes de guardar.", "Error de validación",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        #endregion

    }
}
