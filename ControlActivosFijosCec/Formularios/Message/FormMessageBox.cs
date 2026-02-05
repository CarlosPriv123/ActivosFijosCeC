using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlActivosFijosCec.Formularios
{
    public partial class FormMessageBox : FormBase
    {
        #region Variables
        public byte Colores;
        public string? MensajeTexto;
        public string? Titulo;
        #endregion Variables
        public FormMessageBox()
        {
            InitializeComponent();
        }

        #region Metodos
        private void AsignarTema()
        {
            var switch_on = this.Colores;

            btnAceptar.IconColor = SystemColors.Window;
            btnAceptar.ForeColor = SystemColors.Window;

            switch (switch_on)
            {
                case 1:
                    icoError.Visible = true;
                    lblMensaje.ForeColor = Color.Red;
                    pnlTitulo.BackColor = Color.Red;
                    mLblTitulo.BackColor = Color.Red;
                    btnAceptar.BackColor = Color.Red;
                    lblMensaje.Text = MensajeTexto != "" ? MensajeTexto : "Error en el proceso realizado, Consulte con sistemas.";
                    mLblTitulo.Text = string.IsNullOrEmpty(Titulo) ? "Mensaje de Error" : Titulo;
                    pnlInferior.BackColor = Color.Red;
                    //pnlLateralIzquierda.BackColor = Color.Red;
                    pnlLateralDerecha.BackColor = Color.Red;
                    //this.BackColor = Color.Red;
                    break;
                case 2:
                    icoSuccess.Visible = true;
                    lblMensaje.ForeColor = Color.Green;
                    pnlTitulo.BackColor = Color.Green;
                    mLblTitulo.BackColor = Color.Green;
                    btnAceptar.BackColor = Color.Green;
                    lblMensaje.Text = MensajeTexto != "" ? MensajeTexto : "Proceso concluido Satisfactoriamente.";
                    mLblTitulo.Text = string.IsNullOrEmpty(Titulo) ? "Mensaje Satisfactorio" : Titulo;
                    pnlInferior.BackColor = Color.Green;
                    //pnlLateralIzquierda.BackColor = Color.Green;
                    pnlLateralDerecha.BackColor = Color.Green;
                    //this.BackColor = Color.Green;
                    break;
                default:
                    icoWarning.Visible = true;
                    lblMensaje.ForeColor = Color.DarkOrange;
                    pnlTitulo.BackColor = Color.DarkOrange;
                    mLblTitulo.BackColor = Color.DarkOrange;
                    btnAceptar.BackColor = Color.DarkOrange;
                    lblMensaje.Text = MensajeTexto != "" ? MensajeTexto : "";
                    mLblTitulo.Text = string.IsNullOrEmpty(Titulo) ? "Mensaje de Advertencia" : Titulo;
                    pnlInferior.BackColor = Color.DarkOrange;
                    //pnlLateralIzquierda.BackColor = Color.DarkOrange;
                    pnlLateralDerecha.BackColor = Color.DarkOrange;
                    //this.BackColor = Color.DarkOrange;
                    break;
            }
        }
        #endregion  Metodos

        #region Formulario

        private void FormMessageBox_Shown(object sender, EventArgs e)
        {
            AsignarTema();
        }

        public override void FormBase_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        #endregion Formulario

        #region Botones
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion Botones       
    }
}
