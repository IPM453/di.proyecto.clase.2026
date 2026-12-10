using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.Servicios.Interfaces;
using di.proyecto.clase._2026.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace di.proyecto.clase._2026.ViewModel
{
    public class ModeloArticuloViewModel : ValidatableViewModel
    {
        #region Propiedades privadas
        private readonly IModeloArticuloServicio _modeloArticuloServicio;
        private string? _nombre;
        private string? _descripcion;
        private string? _modelo;
        private string? _marca;
        private Tipoarticulo? _tipoArticulo;
        private List<Tipoarticulo>? _tiposArticulos;
        private string _errorMessage;
        #endregion



        #region Propiedades públicas
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(45, ErrorMessage = "El nombre no puede tener más de 45 caracteres")]
        public string? Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        public string? Descripcion
        {
            get => _descripcion;
            set => SetProperty(ref _descripcion, value);
        }

        [StringLength(255, ErrorMessage = "El modelo no puede tener más de 255 caracteres")]
        public string? Modelo
        {
            get => _modelo;
            set => SetProperty(ref _modelo, value);
        }

        [StringLength(255, ErrorMessage = "El modelo no puede tener más de 255 caracteres")]
        public string? Marca
        {
            get => _marca;
            set => SetProperty(ref _marca, value);
        }

        [Required(ErrorMessage = "El tipo del articulo es obligatorio")]
        public Tipoarticulo? TipoSeleccionado
        {
            get => _tipoArticulo;
            set => SetProperty(ref _tipoArticulo, value);
        }

        public List<Tipoarticulo>? TiposArticulos
        {
            get => _tiposArticulos;
            set => SetProperty(ref _tiposArticulos, value);
        }

        public ICommand GuardarCommand { get; private set; }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }
        #endregion



        #region Contructor e Inicializa
        public ModeloArticuloViewModel(IModeloArticuloServicio modeloArticuloServicio)
        {
            _modeloArticuloServicio = modeloArticuloServicio
                ?? throw new ArgumentNullException(nameof(modeloArticuloServicio));
            _tiposArticulos = new List<Tipoarticulo>();
        }
        public async Task InicializaASync()
        {
            TiposArticulos = await _modeloArticuloServicio.ObtenerTiposAsync();
        }
        #endregion



        #region Métodos privados

        #endregion



        #region Métodos públicos
        public async Task GuardarAsync()
        {
            ValidateAll();
            if (!HasErrors)
            {
                Modeloarticulo modeloarticulo = new Modeloarticulo
                {
                    Nombre = Nombre?.Trim(),
                    Descripcion = Descripcion?.Trim(),
                    Modelo = Modelo?.Trim(),
                    Marca = Marca?.Trim(),
                    Tipo = TipoSeleccionado?.Idtipoarticulo
                };
                _modeloArticuloServicio.Add(modeloarticulo);
                await _modeloArticuloServicio.SaveChangesAsync();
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
