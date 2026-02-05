using ControlActivosFijosCec.Repositorys;
using ControlActivosFijosCec.Utilitarios;
using ControlActivosFijosCec.Utils;
using Microsoft.Extensions.DependencyInjection;
using Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tools;

namespace ControlActivosFijosCec.Formularios
{
    public partial class FormSubMenu : FormBase
    {
        #region Repository
        private readonly IRepository _ArbolOpcionesRepository;

        #endregion Repository

        #region Variables
        List<MenuOpcionesDto>? _MenuOpcionesDtos;
        //public EnviaFacturasOffline? _EnviaFacturasOffline;
        #endregion Variables

        public static FormSubMenu? FSubMenu;

        public FormSubMenu()
        {
            InitializeComponent();

            FSubMenu = this;

            #region Instanciar Repository
            EjecutarConsultasSql.InstanciarRepository(ref _ArbolOpcionesRepository!, "ArbolOpciones");           
            #endregion
        }

        #region Formulario

        private async void FormSubMenu_Shown(object sender, EventArgs e)
        {           
            mLblTitulo.Text = this.Tag!.ToString();
            try
            {
                var res = await ArmaArbol(Principal.FMain.CodigoPadreMenu!);
            }
            catch (Exception ex)
            {
                MostrarMensajes(ex.Message, 1);
            }
        }

        public override void FormBase_FormClosing(object sender, FormClosingEventArgs e)
        {
            Principal.FMain.pnlMenu.Width = Principal.C_WithMenuMaximo;
        }

        #endregion Formulario

        #region Click
        private void TvwMenu_DoubleClick(object sender, EventArgs e)
        {
            AbrirFormulario();
        }
        #endregion Click

        #region Metodos
        private async Task<bool> ArmaArbol(string pCodigoPadre)
        {
            this.tvwMenu.Nodes.Clear();

            TreeNode nodo = new TreeNode();

            nodo.Text = mLblTitulo.Text;//"Menú";

            nodo.Name = pCodigoPadre;//"Z";

            this.tvwMenu.Nodes.Add(nodo);

            _ = await LlenarDto();

            UtilFunciones.CrearNodosMenuArbol(pCodigoPadre, nodo, this.tvwMenu, _MenuOpcionesDtos!);

            this.tvwMenu.Select();
            //this.tvwMenu.SelectedNode.Expand();

            this.tvwMenu.Refresh();

            return true;
        }

        private void AbrirFormulario()
        {
            try
            {
                if (tvwMenu.SelectedNode != null)
                    if (tvwMenu.SelectedNode.Tag != null && !string.IsNullOrEmpty(tvwMenu.SelectedNode.Tag.ToString()))
                    {

                        string switch_on = tvwMenu.SelectedNode.Name.ToString();

                        var codigoAcceso = Principal.AccesosUsuarioDtos!.Where(x => x.CodigoAcceso == switch_on).FirstOrDefault();

                        if (Principal.AccesosUsuarioDtos!.Count > 0 && codigoAcceso != null)
                        {
                            var evento = tvwMenu.SelectedNode.Tag.ToString();

                            switch (switch_on)
                            {
                                case "00001":
                                    if (evento == "FrmAutorizacionConfirmacionOrdenesCompra 2")
                                    {
                                        MostrarMensajes("Sin Acceso", 3, "Mensaje al Usuario");
                                    }
                                    else
                                        MostrarMensajes("El Usuario no tiene acceso a la opcion elegida, por favor revise.", 3, "Mensaje al Usuario");
                                    break;
                                case "FrmAutorizacionConfirmacionOrdenesCompra 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "FrmBusquedaRecibosCaja 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "FrmInicioFacturacionComercial 2":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "FrmInicioFacturacionComercial 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "frmNotaVentaComercial 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "FrmListadoNotaVentaComercial 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "GridReportePedidosSucursalCentralComercial 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "FrmDistribucionAlmacenDeposito 1":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "FrmDistribucionAlmacenDeposito 2":
                                    MostrarMensajes("sinAcceso", 3);
                                    break;
                                case "41102": // Envia factura por contingencia
                                    var assy = System.Reflection.Assembly.GetExecutingAssembly();
                                    UtilFunciones.AbrirFormularioReflexionGlobal(evento!, this.MdiParent!, assy, 2);//Nota Puedes pasar mas parametros Ejemplo:AbrirFormularioReflexion("FormMiFormulario", this.MdiParent, Assembly.GetExecutingAssembly(), "texto", 123, true);
                                    break;
                                case "41003": // AnularNotaCreditoDeb
                                    var ancd = System.Reflection.Assembly.GetExecutingAssembly();
                                    UtilFunciones.AbrirFormularioReflexionGlobal(evento!, this.MdiParent!, ancd, 2);
                                    break;
                                default:
                                    var ass = System.Reflection.Assembly.GetExecutingAssembly();
                                    UtilFunciones.AbrirFormularioReflexionGlobal(evento!, this.MdiParent!, ass);
                                    break;
                            }

                            this.Hide();

                        }
                        else
                        {
                            if (Principal.AccesosUsuarioDtos!.Count > 0)
                            {
                                MostrarMensajes("Usted no tiene acceso a esta opcion, por favor consulte con el administrador del sistema.", 3);
                            }
                            else
                            {
                                MostrarMensajes("Usted no tiene ningun perfil asignado en el Sistema, por favor consulte con el administrador del sistema.", 3);
                            }
                        }
                    }
            }
            catch (Exception ex)
            {
                if(ex.Message.Contains("(Parameter 'type')"))
                    MostrarMensajes("La opcion no tiene configurado el evento respectivo, por favor comuniquese con el departamento de Sistemas.", 1);
                else
                    MostrarMensajes(ex.Message, 1);
            }
        }

        private async Task<bool> LlenarDto()
        {
            //var param = UtilFunciones.LlenarEntidadParamRequestDto(true, Principal.FMain.CodigoPadreMenu!, "");

            //var resultado = await _ArbolOpcionesRepository.Consultas<EntidadParamRequestDto>(3, param);

            var resultado = await EjecutarConsultasSql.CargarEntidades<MenuOpcionesDto>(_ArbolOpcionesRepository, 3, false, true, Principal.FMain.CodigoPadreMenu!, "");

            _MenuOpcionesDtos = resultado; // SerializarJson.DesSerializar<List<MenuOpcionesDto>>(resultado.Data!);

            return true;
        }

        #endregion Metodos
    }
}
