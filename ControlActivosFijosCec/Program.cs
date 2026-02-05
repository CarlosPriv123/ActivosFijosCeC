using ControlActivosFijosCec.Formularios;
using ControlActivosFijosCec.Repositorys;
using ControlActivosFijosCec.Services;
using ControlActivosFijosCec.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Models.Themes;
using Serilog;
using System.Windows.Forms.Design;

namespace ControlActivosFijosCec
{
    internal static class Program
    {

        #region Variables
        public static IHost AppHost { get; private set; } = null!;

        public static Serilog.ILogger Logger = null!;

        public static string NombreSp { get; set; } = null!;

        public static BackColor BackColorDto { get; set; } = new BackColor
        {
            colorR = 0,
            colorG = 55,
            colorB = 82
        };

        public static ForeColor ForeColorDto { get; set; } = new ForeColor
        {
            colorR = 255,
            colorG = 255,
            colorB = 255
        };
        #endregion 

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            #region Crear Directorios
            if (!System.IO.Directory.Exists("c:\\xmlpos"))
            {
                System.IO.Directory.CreateDirectory("c:\\xmlpos");
            }

            if (!System.IO.Directory.Exists("c:\\xmlpos\\Logs"))
            {
                System.IO.Directory.CreateDirectory("c:\\xmlpos\\Logs");
            }
            #endregion

            #region Themes

            UtilFunciones.AsignarTheme();

            #endregion Themes
            Logger = new LoggerConfiguration()
            .WriteTo.File(@"C:\xmlpos\Logs\logs.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

            Log.Logger = Logger;

            #region HttpClientFactory
            AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddHttpClient(); // Registro de IHttpClientFactory
                services.AddTransient<IApiService, ApiService>(); // Tu servicio personalizado
                services.AddTransient<IRepository, Repository>(sp => new Repository(NombreSp)); // Registro del repositorio
                //services.AddTransient<BackColor>(); // Registro del DTO de color de fondo
                //services.AddTransient<ForeColor>(); // Registro del DTO de color de primer plano

                //------CODIGO TEMPORAL --- BUSCAR OTRO METODO
                ///----Esto sólo se debe utilizar para propósitos de prueba ya que el cli ente se saltará SSL / TLS controles de seguridad.
                services.AddHttpClient("InsecureClient")
                .ConfigurePrimaryHttpMessageHandler(() =>
                    new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback =
                            (sender, cert, chain, sslPolicyErrors) => true   // solo DEV
                    });
            })
            .Build();
            #endregion

            #region Serilog
            Logger = new LoggerConfiguration()
           .WriteTo.Console(outputTemplate: "{Timestamp:HH:mm} [{Level}] ({ThreadId}) {Message}{NewLine}{Exception}")
           .WriteTo.File(@"C:\xmlpos\Logs\logs.txt", rollingInterval: RollingInterval.Day)
           .CreateLogger();

            Log.Logger = Logger;
            #endregion 

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Principal());
        }
    }
}