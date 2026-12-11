using di.proyecto.clase._2026.Datos.Repositorios;
using di.proyecto.clase._2026.Modelos;
using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.Servicios.Interfaces;
using di.proyecto.clase._2026.ViewModel;
using di.proyecto.clase._2026.vista.Dialogos;
using di.proyecto.clase_2026.Vista.Dialogos;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace di.proyecto.clase._2026
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Defino el contenedor de servicios como un campo privado readonly
        private readonly IServiceProvider _serviceProvider;
        public App()
        {
            // Definimos los servicios para añadir las clases 
            // que queremos inyectar en el contenedor de servicios
            ServiceCollection services = new ServiceCollection();
            // Llamamos al método que tiene las clases que tendremos disponibles
            // en el contenedor de servicios o de objetos en toda la aplicación
            ConfigureServices(services);
            // Construimos el proveedor de servicios
            _serviceProvider = services.BuildServiceProvider();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContextFactory<DiinventarioexamenContext>();
            services.AddLogging();

            // Registramos las ventanas de la aplicación
            services.AddTransient<Login>();
            services.AddTransient<MainWindow>();
            services.AddTransient<Func<Login>>(serviceProvider =>
                () => serviceProvider.GetRequiredService<Login>());
            services.AddTransient<Func<MainWindow>>(serviceProvider =>
                () => serviceProvider.GetRequiredService<MainWindow>());

            // Registramos los repositorios
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddTransient<IUsuarioRepositorio, UsuarioRepositorio>();
            services.AddTransient<IArticuloRepositorio, ArticuloRepositorio>();
            services.AddTransient<ArticuloRepositorio>();
            services.AddTransient<IModeloArticuloRepositorio, ModeloArticuloRepositorio>();

            // Registramos la clase UsuarioSesion como un singleton
            services.AddSingleton<UsuarioSesion>();

            // Registramos los servicios
            services.AddScoped<EspacioServicio>();
            services.AddScoped<DepartamentoServicio>();
            services.AddScoped<UsuarioServicio>();
            services.AddScoped<ModeloArticuloServicio>();
            services.AddTransient<IUsuarioServicio, UsuarioServicio>();
            services.AddTransient<IDialogoServicio, DialogoServicio>();
            services.AddTransient<IModeloArticuloServicio, ModeloArticuloServicio>();
            services.AddTransient<IArticuloServicio, ArticuloServicio>();
            services.AddTransient<ArticuloServicio>();

            // Registramos los diálogos 
            services.AddTransient<DialogoModeloArticulo>();
            services.AddTransient<DialogoArticulo>();
            services.AddTransient<DialogoUsuario>();

            // Registramos los ViewModels
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<ModeloArticuloViewModel>();
            services.AddTransient<ArticuloViewModel>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            // Llamamos al método base para asegurarnos de que la inicialización
            // de la aplicación se realice correctamente
            base.OnStartup(e);
            Login login = _serviceProvider.GetRequiredService<Login>();
            MainWindow = login;
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            login.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            if (_serviceProvider is IDisposable disposable)
                disposable.Dispose();
        }
    }

}
