using ControlActivosFijosCec.Utils;
using System.ComponentModel;
using System.Runtime.InteropServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ControlActivosFijosCec.Formularios
{
    public partial class FormBase : Form
    {
        #region Mover Formulario
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        #endregion Mover Formulario

        #region Variables

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Color BackColorEnter { get; set; }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]

        public Color ForeColorEnter { get; set; }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]

        public Color ForeColorLostFocus { get; set; }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]

        public Color BackColorLostFocus { get; set; }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]

        public Color FbtnColor { get; set; } = Color.FromArgb(0, 55, 82);

        #region VarForm

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FormLoading _Loading { get; set; }

        #endregion VarForm

        #region Privados
        private int _colorR = 0;
        private int _colorG = 55;
        private int _colorB = 82;

        #endregion Privados

        #endregion Variables
        public FormBase()
        {
            InitializeComponent();
        }

        #region Formulario

        public virtual void FormBase_Load(object sender, EventArgs e)
        {
            BackColorEnter = Color.FromArgb(255, 255, 192);//Color.FromArgb(255, 245, 190);

            ForeColorEnter = Color.FromArgb(45, 60, 190);//Color.FromArgb(255, 245, 190);

            ForeColorLostFocus = Color.FromArgb(45, 60, 100);//Color.FromArgb(255, 245, 190);

            BackColorLostFocus = Color.FromArgb(255, 255, 255);

            _colorR = Program.BackColorDto.colorR;
            _colorG = Program.BackColorDto.colorG;
            _colorB = Program.BackColorDto.colorB;

            this.mLblTitulo.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);


            AssignEnterEvent(this);

            AssignLostFocusEvent(this);

            AsignarKeyPressEvent(this);

            AsignarTheme();

            HeaderDgwColor(this);

            AsignarFonts(this);

            this.Left = this.Left + 17;
        }

        public virtual void FormBase_FormClosing(object sender, FormClosingEventArgs e)
        {
            FormSubMenu.FSubMenu!.Visible = true;
        }

        #endregion Formulario

        #region Metodos

        public virtual void MostrarMensajes(string pMensaje, byte pOpciones, string pTitulo = "")
        {
            this.Visible = false;

            UtilFunciones.VentanaMessageBox(pMensaje, pOpciones, pTitulo);

            this.Visible = true;
        }

        public void AbrirLoading()
        {
            _Loading = new FormLoading();
            _Loading.Show();
        }

        public void CerrarLoading()
        {
            if (_Loading != null)
            {
                _Loading.Close();

                _Loading.Dispose();

                _Loading = null!;
            }
        }

        public void AsignarTheme()
        {
            _colorR = Program.BackColorDto.colorR;
            _colorG = Program.BackColorDto.colorG;
            _colorB = Program.BackColorDto.colorB;

            fbtnClose.FlatAppearance.BorderColor = Color.FromArgb(_colorR, _colorG, _colorB);

            fbtnClose.IconColor = Color.FromArgb(_colorR, _colorG, _colorB);

            pnlInferior.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);

            pnlLateralDerecha.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);

            pnlLateralIzquierdo.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);

            #region Titulo
            pnlTitulo.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);

            mLblTitulo.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);
            #endregion Titulo

            foreach (Control control in this.Controls)
            {
                if (control is FontAwesome.Sharp.IconButton || control is FontAwesome.Sharp.IconPictureBox || control is Panel)
                {
                    AsignarColorObjeto(control);

                }
                else if (control.HasChildren)
                {
                    if (control is FontAwesome.Sharp.IconButton || control is FontAwesome.Sharp.IconPictureBox || control is Panel)
                    {
                        AsignarColorObjeto(control);

                    }
                }
            }
        }

        private void AsignarColorObjeto(Control control)
        {
            if (control is FontAwesome.Sharp.IconPictureBox)
            {
                var icon = (FontAwesome.Sharp.IconPictureBox)control;

                if (icon.Name.Substring(0, 4) == "icon")
                    icon.IconColor = Color.FromArgb(_colorR, _colorG, _colorB);

            }
            else if (control is FontAwesome.Sharp.IconButton)
            {
                var btn = (FontAwesome.Sharp.IconButton)control;

                if (btn.Name.Substring(0, 4) == "fbtn")
                    btn.IconColor = Color.FromArgb(_colorR, _colorG, _colorB);

            }
            else if (control is Panel)
            {
                var pnl = (Panel)control;

                if (pnl.Name.Substring(0, 3) == "pnl")
                    pnl.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);

            }
        }

        #endregion Metodos  

        #region Componentes

        private void mlblTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        public virtual void fbtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion Componentes

        #region Eventos

        private void AssignEnterEvent(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is MaskedTextBox)
                {
                    if (control is MaskedTextBox)
                        control.Enter += new EventHandler(MaskedTextBox_Enter!);
                    else
                        control.Enter += new EventHandler(TextBox_Enter!);

                }
                else if (control.HasChildren)
                {
                    AssignEnterEvent(control);
                }
            }
        }

        private void AssignLostFocusEvent(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is MaskedTextBox)
                {
                    if (control is MaskedTextBox)
                        control.LostFocus += new EventHandler(MaskedTextBox_LostFocus!);
                    else
                        control.LostFocus += new EventHandler(TextBox_LostFocus!);

                }
                else if (control.HasChildren)
                {
                    AssignLostFocusEvent(control);
                }
            }
        }

        private void AsignarKeyPressEvent(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is MaskedTextBox || control is ComboBox || control is DateTimePicker || control is CheckBox)
                {
                    control.KeyPress += new KeyPressEventHandler(TextBox_KeyPress!);
                }
                else if (control.HasChildren)
                {
                    AsignarKeyPressEvent(control);
                }
            }
        }

        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                e.Handled = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            var txt = (TextBox)sender;

            if (!txt.ReadOnly)
            {
                txt.BackColor = BackColorEnter;

                txt.ForeColor = ForeColorEnter;

                txt.SelectAll();
            }
        }

        private void MaskedTextBox_Enter(object sender, EventArgs e)
        {
            var txt = (MaskedTextBox)sender;

            if (!txt.ReadOnly)
            {
                txt.BackColor = BackColorEnter;

                txt.ForeColor = ForeColorEnter;

                txt.SelectAll();
            }
        }

        private void TextBox_LostFocus(object sender, EventArgs e)
        {
            var txt = (TextBox)sender;

            if (!txt.ReadOnly)
            {
                txt.BackColor = BackColorLostFocus;

                txt.ForeColor = ForeColorLostFocus;
            }

        }

        private void MaskedTextBox_LostFocus(object sender, EventArgs e)
        {
            var txt = (MaskedTextBox)sender;

            if (!txt.ReadOnly)
            {
                txt.BackColor = BackColorLostFocus;

                txt.ForeColor = ForeColorLostFocus;
            }
        }

        private void HeaderDgwColor(Control parent)
        {
            Color infoTextColor = SystemColors.InfoText;

            foreach (Control control in parent.Controls)
            {
                if (control is DataGridView || control is FontAwesome.Sharp.IconButton)
                {
                    if (control is DataGridView)
                    {
                        var dgw = (DataGridView)control;

                        dgw.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(_colorR, _colorG, _colorB);

                        dgw.ColumnHeadersDefaultCellStyle.ForeColor = Color.GhostWhite;
                    }
                    else if (control is Label)
                    {
                        var label = (Label)control;

                        label.ForeColor = infoTextColor;
                    }
                }
                else if (control.HasChildren)
                {
                    HeaderDgwColor(control);
                }
            }
        }

        private void AsignarFonts(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox || control is MaskedTextBox || control is ComboBox || control is DateTimePicker || control is CheckBox)
                {
                    control.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
                }
                else if (control.HasChildren)
                {
                    AsignarFonts(control);
                }
            }
        }
        #endregion Eventos
    }
}
