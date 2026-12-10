using di.proyecto.clase._2026.ViewModel;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace di.proyecto.clase_2026.Vista.Dialogos
{
    public partial class DialogoModeloArticulo : MetroWindow
    {
       private readonly ModeloArticuloViewModel _modeloArticuloViewModel;
        public DialogoModeloArticulo(ModeloArticuloViewModel modeloArticuloViewModel)
        {
            InitializeComponent();
            _modeloArticuloViewModel = modeloArticuloViewModel;
            DataContext = _modeloArticuloViewModel;
        }

        private async void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _modeloArticuloViewModel.InicializaASync();
        }

        private async void btnGuardarModeloArticulo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _modeloArticuloViewModel.GuardarAsync();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                this.ShowMessageAsync("ERROR DE LA BD MAMAÑEMA", $"Error al guardar el modelo de artículo: {ex.Message}");
            }

            }
    }
}
