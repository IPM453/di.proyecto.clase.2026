using di.proyecto.clase._2026.Servicios.Interfaces;
using di.proyecto.clase._2026.ViewModel.Base;
using di.proyecto.clase._2026.vista.Dialogos;
using di.proyecto.clase_2026.Vista.Dialogos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace di.proyecto.clase._2026.ViewModel
{
    public class MainWindowViewModel : ValidatableViewModel
    {
        #region Propiedades privadas
        private readonly IDialogoServicio _dialogoServicio;
        #endregion



        #region Contructor e Inicialización
        public MainWindowViewModel(IDialogoServicio dialogoServicio)
        {
            _dialogoServicio = dialogoServicio
                ?? throw new ArgumentNullException(nameof(dialogoServicio));
            Inicializa();
        }

        private void Inicializa()
        {
            ModeloArticuloCommand = CreateCommand( () => _dialogoServicio.Show<DialogoModeloArticulo>());
            UsuarioCommand = CreateCommand(() => _dialogoServicio.Show<DialogoUsuario>());
            ArticuloCommand = CreateCommand(() => _dialogoServicio.Show<DialogoArticulo>());
        }
        #endregion



        #region Propiedades públicas
        public ICommand ModeloArticuloCommand { get; private set; }
        public ICommand UsuarioCommand { get; private set; }
        public ICommand ArticuloCommand { get; private set; }
        #endregion
    }
}
