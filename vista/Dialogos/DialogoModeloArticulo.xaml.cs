using di.proyecto.clase._2026.ViewModel;
using MahApps.Metro.Controls;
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
    }
}
