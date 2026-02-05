namespace ControlActivosFijosCec.Formularios
{
    partial class FormMessageBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            icoWarning = new FontAwesome.Sharp.IconPictureBox();
            icoError = new FontAwesome.Sharp.IconPictureBox();
            icoSuccess = new FontAwesome.Sharp.IconPictureBox();
            btnCancelar = new FontAwesome.Sharp.IconButton();
            btnAceptar = new FontAwesome.Sharp.IconButton();
            lblMensaje = new Label();
            pnlTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)icoWarning).BeginInit();
            ((System.ComponentModel.ISupportInitialize)icoError).BeginInit();
            ((System.ComponentModel.ISupportInitialize)icoSuccess).BeginInit();
            SuspendLayout();
            // 
            // mLblTitulo
            // 
            mLblTitulo.Size = new Size(387, 18);
            // 
            // pnlTitulo
            // 
            pnlTitulo.BackColor = Color.FromArgb(0, 55, 82);
            pnlTitulo.Size = new Size(409, 21);
            // 
            // fbtnClose
            // 
            fbtnClose.FlatAppearance.BorderColor = Color.FromArgb(0, 55, 82);
            fbtnClose.FlatAppearance.BorderSize = 0;
            fbtnClose.IconColor = Color.FromArgb(0, 55, 82);
            fbtnClose.Location = new Point(387, 0);
            fbtnClose.Size = new Size(22, 21);
            // 
            // pnlInferior
            // 
            pnlInferior.BackColor = Color.FromArgb(0, 55, 82);
            pnlInferior.Location = new Point(0, 242);
            pnlInferior.Size = new Size(409, 2);
            // 
            // pnlLateralDerecha
            // 
            pnlLateralDerecha.BackColor = Color.FromArgb(0, 55, 82);
            pnlLateralDerecha.Location = new Point(407, 21);
            pnlLateralDerecha.Size = new Size(2, 221);
            // 
            // pnlLateralIzquierdo
            // 
            pnlLateralIzquierdo.BackColor = Color.FromArgb(0, 55, 82);
            pnlLateralIzquierdo.Location = new Point(0, 21);
            pnlLateralIzquierdo.Size = new Size(2, 221);
            // 
            // icoWarning
            // 
            icoWarning.BackColor = SystemColors.Window;
            icoWarning.ForeColor = Color.DarkOrange;
            icoWarning.IconChar = FontAwesome.Sharp.IconChar.Warning;
            icoWarning.IconColor = Color.DarkOrange;
            icoWarning.IconFont = FontAwesome.Sharp.IconFont.Auto;
            icoWarning.IconSize = 27;
            icoWarning.Location = new Point(191, 27);
            icoWarning.Name = "icoWarning";
            icoWarning.Size = new Size(27, 28);
            icoWarning.SizeMode = PictureBoxSizeMode.StretchImage;
            icoWarning.TabIndex = 32;
            icoWarning.TabStop = false;
            icoWarning.Visible = false;
            // 
            // icoError
            // 
            icoError.BackColor = SystemColors.Window;
            icoError.ForeColor = Color.Red;
            icoError.IconChar = FontAwesome.Sharp.IconChar.TimesRectangle;
            icoError.IconColor = Color.Red;
            icoError.IconFont = FontAwesome.Sharp.IconFont.Solid;
            icoError.IconSize = 27;
            icoError.Location = new Point(191, 27);
            icoError.Margin = new Padding(1);
            icoError.Name = "icoError";
            icoError.Size = new Size(27, 28);
            icoError.SizeMode = PictureBoxSizeMode.StretchImage;
            icoError.TabIndex = 36;
            icoError.TabStop = false;
            icoError.Visible = false;
            // 
            // icoSuccess
            // 
            icoSuccess.BackColor = Color.Green;
            icoSuccess.ForeColor = SystemColors.Window;
            icoSuccess.IconChar = FontAwesome.Sharp.IconChar.CheckSquare;
            icoSuccess.IconColor = SystemColors.Window;
            icoSuccess.IconFont = FontAwesome.Sharp.IconFont.Solid;
            icoSuccess.IconSize = 27;
            icoSuccess.Location = new Point(191, 28);
            icoSuccess.Name = "icoSuccess";
            icoSuccess.Size = new Size(27, 28);
            icoSuccess.TabIndex = 35;
            icoSuccess.TabStop = false;
            icoSuccess.Visible = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.Window;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnCancelar.ForeColor = Color.FromArgb(45, 60, 100);
            btnCancelar.IconChar = FontAwesome.Sharp.IconChar.ExternalLinkAlt;
            btnCancelar.IconColor = Color.FromArgb(45, 60, 100);
            btnCancelar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCancelar.IconSize = 24;
            btnCancelar.Location = new Point(306, 205);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(77, 26);
            btnCancelar.TabIndex = 34;
            btnCancelar.Text = "&Cancelar";
            btnCancelar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Visible = false;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = SystemColors.Window;
            btnAceptar.FlatAppearance.MouseOverBackColor = Color.Silver;
            btnAceptar.ForeColor = Color.FromArgb(45, 60, 100);
            btnAceptar.IconChar = FontAwesome.Sharp.IconChar.Windows;
            btnAceptar.IconColor = Color.FromArgb(45, 60, 100);
            btnAceptar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAceptar.IconSize = 24;
            btnAceptar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAceptar.Location = new Point(164, 205);
            btnAceptar.Margin = new Padding(1);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(81, 26);
            btnAceptar.TabIndex = 33;
            btnAceptar.Text = "&Aceptar";
            btnAceptar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.BackColor = Color.Transparent;
            lblMensaje.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMensaje.ForeColor = SystemColors.Window;
            lblMensaje.Location = new Point(11, 60);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(387, 133);
            lblMensaje.TabIndex = 31;
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormMessageBox
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColorEnter = Color.FromArgb(255, 255, 192);
            BackColorLostFocus = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(409, 244);
            Controls.Add(icoWarning);
            Controls.Add(icoError);
            Controls.Add(icoSuccess);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(lblMensaje);
            ForeColorEnter = Color.FromArgb(45, 60, 190);
            ForeColorLostFocus = Color.FromArgb(45, 60, 100);
            Name = "FormMessageBox";
            Text = "FormMessageBox";
            TopMost = true;
            Shown += FormMessageBox_Shown;
            Controls.SetChildIndex(pnlTitulo, 0);
            Controls.SetChildIndex(pnlInferior, 0);
            Controls.SetChildIndex(pnlLateralDerecha, 0);
            Controls.SetChildIndex(pnlLateralIzquierdo, 0);
            Controls.SetChildIndex(lblMensaje, 0);
            Controls.SetChildIndex(btnAceptar, 0);
            Controls.SetChildIndex(btnCancelar, 0);
            Controls.SetChildIndex(icoSuccess, 0);
            Controls.SetChildIndex(icoError, 0);
            Controls.SetChildIndex(icoWarning, 0);
            pnlTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)icoWarning).EndInit();
            ((System.ComponentModel.ISupportInitialize)icoError).EndInit();
            ((System.ComponentModel.ISupportInitialize)icoSuccess).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconPictureBox icoWarning;
        private FontAwesome.Sharp.IconPictureBox icoError;
        private FontAwesome.Sharp.IconPictureBox icoSuccess;
        private FontAwesome.Sharp.IconButton btnCancelar;
        private FontAwesome.Sharp.IconButton btnAceptar;
        public Label lblMensaje;
    }
}