using ControlActivosFijosCec.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Windows.Themes;
using Models;
using Models.Themes;
using Org.BouncyCastle.Asn1.Ocsp;
using Serilog;
using System.ComponentModel;
using System.Configuration;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Tools;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace ControlActivosFijosCec.Formularios
{
    public partial class Principal : Form
    {
        #region Variables 
        private string _Wcoi;

        #region Mover Formulario
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);
        #endregion

        #region String
        public static string? Token { get; set; }
        public static string? TokenSfe { get; set; }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public string? CodigoPadreMenu { get; set; }

        public static string? SiadcoSrlId { get; set; }
        public static string? GestorBd { get; set; }
        #endregion

        #region Int
        public static int CodigoRegistroEvento { get; set; }
        #endregion

        #region Entidades
        public static UsuarioLogueadoDto? UsuarioLogueadoDto { get; set; }
        public static SucursalBusquedaDto? SucursalBusquedaDto { get; set; }
        public static List<AccesosUsuarioDto>? AccesosUsuarioDtos { get; set; }
        public static List<ConfigListDto>? ConfigListDtos { get; set; }
        public static ConfigRequestDto? ConfigRequestDto { get; set; }
        #endregion

        #region Custom Color
        public System.Drawing.Color ColorPrimario;
        public System.Drawing.Color ColorSecundario;
        public System.Drawing.Color ColorTerciario;
        public System.Drawing.Color ColorCuarto;
        #endregion

        #region Menu Lateral
        public const int C_WithMenuMinimo = 56;
        public const int C_WithMenuMaximo = 197;
        private Size _sizeNormal;
        #endregion

        #endregion Variables 

        #region Win32 Maximize Fix (MULTI-MONITOR)
        private const int WM_GETMINMAXINFO = 0x0024;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }
        #endregion

        #region Config
        public static string? WVERSION { get; set; }
        public static string? WDIR_COPIA_DIGITAL { get; set; }
        public static int WMAIL_PUERTO { get; set; }
        public static string? WMAIL_DE { get; set; }
        public static string? WPASSWROD_MAIL { get; set; }
        public static string? WHOST_SMPT { get; set; }
        public static string? WTELEFONO_SUCURSAL { get; set; }
        public static string? WNIT_EMPRESA { get; set; }
        public static int WCOI { get; set; }
        public static int WCLICENCIA { get; set; }
        #endregion

        #region Formulario static
        private static Principal? fMain;
        public static Principal FMain { get => fMain!; set => fMain = value; }
        #endregion

        public Principal()
        {
            InitializeComponent();
            CustomizeDesign();
            FMain = this;

            #region AppConfig
            var config = Program.AppHost.Services.GetRequiredService<IConfiguration>();

            SiadcoSrlId = "HHyc2zkmEOSWDMTZejlGlxC2P69wdZAw";

            _Wcoi = ConfigurationManager.AppSettings["WCOI"]!;
            Principal.WCOI = Convert.ToInt32(_Wcoi);

            GestorBd = ConfigurationManager.AppSettings["GestorBd"]!;
            #endregion

 
        }

        private void Principal_Resize(object sender, EventArgs e)
        {
            // Centrar solo si el estado es Normal
            if (this.WindowState == FormWindowState.Normal)
            {
                CenterFormInCurrentScreen();
            }
        }

        private void CenterFormInCurrentScreen()
        {
            // Obtener la pantalla donde está la ventana actualmente
            Screen screen = Screen.FromControl(this);

            int x = screen.WorkingArea.X + (screen.WorkingArea.Width - this.Width) / 2;
            int y = screen.WorkingArea.Y + (screen.WorkingArea.Height - this.Height) / 2;

            this.Location = new Point(x, y);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_GETMINMAXINFO)
            {
                WmGetMinMaxInfo(m.HWnd, m.LParam);
                return;
            }
            base.WndProc(ref m);
        }

        private void WmGetMinMaxInfo(IntPtr hwnd, IntPtr lParam)
        {
            MINMAXINFO mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);

            // Obtener el monitor donde se encuentra la ventana actualmente
            Screen screen = Screen.FromHandle(hwnd);

            // Si el monitor es el primario, el sistema suele manejarlo bien, 
            // pero para monitores secundarios necesitamos ajustar las coordenadas.
            Rectangle workArea = screen.WorkingArea;
            Rectangle monitorArea = screen.Bounds;

            // ptMaxSize: El tamaño total que ocupará al maximizarse
            mmi.ptMaxSize.x = workArea.Width;
            mmi.ptMaxSize.y = workArea.Height;

            // ptMaxPosition: La posición donde debe empezar (esquina superior izquierda)
            // En multimonitor, esto debe ser relativo al monitor actual.
            mmi.ptMaxPosition.x = Math.Abs(workArea.Left - monitorArea.Left);
            mmi.ptMaxPosition.y = Math.Abs(workArea.Top - monitorArea.Top);

            Marshal.StructureToPtr(mmi, lParam, true);
        }

        #region SubmenusPanel
        private void CustomizeDesign()
        {
            FpanelAutenticacionSeguridad.Visible = false;
            FpanelConfiguracionBase.Visible = false;
        }
        private void HideSubMenu()
        {
            if (FpanelAutenticacionSeguridad.Visible == true)
                FpanelAutenticacionSeguridad.Visible = false;
            if (FpanelConfiguracionBase.Visible == true)
                FpanelConfiguracionBase.Visible = false;
        }

        private void ShowSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                HideSubMenu();
                subMenu.Visible = true;
            }
            else
                subMenu.Visible = false;
        }
        #endregion SubmenusPanel
        private void fBtnAutenticacionSeguridad_Click(object sender, EventArgs e)
        {
            ShowSubMenu(FpanelAutenticacionSeguridad);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void btnPermisos_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void btnCambiarPassword_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void fBtnConfiguracionBase_Click(object sender, EventArgs e)
        {
            ShowSubMenu(FpanelConfiguracionBase);
        }

        private void btnSedes_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void btnAreas_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void btnUbicaciones_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void btnEncargados_Click(object sender, EventArgs e)
        {
            // code 
            HideSubMenu();
        }

        private void fbtnMostrarOcultarMenu_Click(object sender, EventArgs e)
        {
            if (pnlMenu.Width == C_WithMenuMaximo)
            {
                pnlMenu.Width = C_WithMenuMinimo;
            }
            else
                pnlMenu.Width = C_WithMenuMaximo;
        }

        private void fbtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fbtnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void fbtnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                fbtnMaximizar.IconChar = FontAwesome.Sharp.IconChar.WindowRestore;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                fbtnMaximizar.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            }
        }
        private void pnlTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0x112, 0xf012, 0);
            }
        }
    }
}
