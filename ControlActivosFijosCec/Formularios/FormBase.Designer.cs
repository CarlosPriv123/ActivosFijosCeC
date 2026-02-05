namespace ControlActivosFijosCec.Formularios
{
    partial class FormBase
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
            components = new System.ComponentModel.Container();
            mLblTitulo = new Label();
            pnlTitulo = new Panel();
            fbtnClose = new FontAwesome.Sharp.IconButton();
            pnlInferior = new Panel();
            pnlLateralDerecha = new Panel();
            pnlLateralIzquierdo = new Panel();
            toolTipAyuda = new ToolTip(components);
            pnlTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // mLblTitulo
            // 
            mLblTitulo.BackColor = Color.FromArgb(0, 55, 82);
            mLblTitulo.Dock = DockStyle.Top;
            mLblTitulo.Font = new Font("Segoe UI", 9.75F);
            mLblTitulo.ForeColor = Color.GhostWhite;
            mLblTitulo.Location = new Point(0, 0);
            mLblTitulo.Name = "mLblTitulo";
            mLblTitulo.Size = new Size(636, 21);
            mLblTitulo.TabIndex = 26;
            mLblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            mLblTitulo.MouseDown += mlblTitulo_MouseDown;
            // 
            // pnlTitulo
            // 
            pnlTitulo.BackColor = SystemColors.Menu;
            pnlTitulo.Controls.Add(mLblTitulo);
            pnlTitulo.Controls.Add(fbtnClose);
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.ForeColor = Color.FromArgb(45, 60, 100);
            pnlTitulo.Location = new Point(0, 0);
            pnlTitulo.Name = "pnlTitulo";
            pnlTitulo.Size = new Size(658, 24);
            pnlTitulo.TabIndex = 27;
            // 
            // fbtnClose
            // 
            fbtnClose.Cursor = Cursors.Hand;
            fbtnClose.Dock = DockStyle.Right;
            fbtnClose.FlatAppearance.BorderSize = 0;
            fbtnClose.ForeColor = Color.FromArgb(45, 60, 100);
            fbtnClose.IconChar = FontAwesome.Sharp.IconChar.Close;
            fbtnClose.IconColor = Color.FromArgb(45, 60, 100);
            fbtnClose.IconFont = FontAwesome.Sharp.IconFont.Solid;
            fbtnClose.IconSize = 22;
            fbtnClose.Location = new Point(636, 0);
            fbtnClose.Margin = new Padding(0);
            fbtnClose.Name = "fbtnClose";
            fbtnClose.Size = new Size(22, 24);
            fbtnClose.TabIndex = 1;
            fbtnClose.UseVisualStyleBackColor = true;
            fbtnClose.Click += fbtnClose_Click;
            // 
            // pnlInferior
            // 
            pnlInferior.BackColor = Color.FromArgb(44, 90, 141);
            pnlInferior.Dock = DockStyle.Bottom;
            pnlInferior.Location = new Point(0, 457);
            pnlInferior.Name = "pnlInferior";
            pnlInferior.Size = new Size(658, 2);
            pnlInferior.TabIndex = 28;
            // 
            // pnlLateralDerecha
            // 
            pnlLateralDerecha.BackColor = Color.FromArgb(44, 90, 141);
            pnlLateralDerecha.Dock = DockStyle.Right;
            pnlLateralDerecha.Location = new Point(656, 24);
            pnlLateralDerecha.Name = "pnlLateralDerecha";
            pnlLateralDerecha.Size = new Size(2, 433);
            pnlLateralDerecha.TabIndex = 29;
            pnlLateralDerecha.Visible = false;
            // 
            // pnlLateralIzquierdo
            // 
            pnlLateralIzquierdo.BackColor = Color.FromArgb(44, 90, 141);
            pnlLateralIzquierdo.Dock = DockStyle.Left;
            pnlLateralIzquierdo.Location = new Point(0, 24);
            pnlLateralIzquierdo.Name = "pnlLateralIzquierdo";
            pnlLateralIzquierdo.Size = new Size(2, 433);
            pnlLateralIzquierdo.TabIndex = 30;
            // 
            // toolTipAyuda
            // 
            toolTipAyuda.IsBalloon = true;
            toolTipAyuda.ToolTipIcon = ToolTipIcon.Info;
            toolTipAyuda.ToolTipTitle = "Ayuda";
            // 
            // FormBase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GhostWhite;
            ClientSize = new Size(658, 459);
            ControlBox = false;
            Controls.Add(pnlLateralIzquierdo);
            Controls.Add(pnlLateralDerecha);
            Controls.Add(pnlInferior);
            Controls.Add(pnlTitulo);
            DoubleBuffered = true;
            ForeColor = SystemColors.InfoText;
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBase";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += FormBase_FormClosing;
            Load += FormBase_Load;
            MouseDown += mlblTitulo_MouseDown;
            pnlTitulo.ResumeLayout(false);
            BackColorEnter = Color.FromArgb(255, 255, 192);
            ResumeLayout(false);
        }

        #endregion

        public Label mLblTitulo;
        public Panel pnlTitulo;
        public FontAwesome.Sharp.IconButton fbtnClose;
        public Panel pnlInferior;
        public Panel pnlLateralDerecha;
        public Panel pnlLateralIzquierdo;
        public ToolTip toolTipAyuda;
    }
}