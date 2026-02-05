namespace ControlActivosFijosCec.Formularios
{
    partial class FormLoading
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
            label2 = new Label();
            label1 = new Label();
            pbxGif = new PictureBox();
            pnlTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxGif).BeginInit();
            SuspendLayout();
            // 
            // mLblTitulo
            // 
            mLblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            mLblTitulo.Dock = DockStyle.Top;
            mLblTitulo.Location = new Point(0, 0);
            mLblTitulo.Size = new Size(211, 21);
            mLblTitulo.Text = "Procesando...";
            // 
            // pnlTitulo
            // 
            pnlTitulo.Size = new Size(233, 21);
            // 
            // fbtnClose
            // 
            fbtnClose.FlatAppearance.BorderSize = 0;
            fbtnClose.Location = new Point(211, 0);
            fbtnClose.Size = new Size(22, 21);
            // 
            // pnlInferior
            // 
            pnlInferior.Location = new Point(0, 162);
            pnlInferior.Size = new Size(233, 2);
            // 
            // pnlLateralDerecha
            // 
            pnlLateralDerecha.Location = new Point(231, 21);
            pnlLateralDerecha.Size = new Size(2, 141);
            // 
            // pnlLateralIzquierdo
            // 
            pnlLateralIzquierdo.Location = new Point(0, 21);
            pnlLateralIzquierdo.Size = new Size(2, 141);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F);
            label2.ForeColor = Color.FromArgb(45, 60, 100);
            label2.Location = new Point(27, 134);
            label2.Name = "label2";
            label2.Size = new Size(179, 20);
            label2.TabIndex = 33;
            label2.Text = "Procesando Información...";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F);
            label1.ForeColor = Color.FromArgb(45, 60, 100);
            label1.Location = new Point(58, 111);
            label1.Name = "label1";
            label1.Size = new Size(117, 20);
            label1.TabIndex = 32;
            label1.Text = "Por Favor espere";
            // 
            // pbxGif
            // 
            pbxGif.BackgroundImageLayout = ImageLayout.Stretch;
            pbxGif.Image = Resources.loading;
            pbxGif.Location = new Point(67, 27);
            pbxGif.Name = "pbxGif";
            pbxGif.Size = new Size(98, 81);
            pbxGif.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxGif.TabIndex = 31;
            pbxGif.TabStop = false;
            // 
            // FormLoading
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColorEnter = Color.FromArgb(255, 255, 192);
            BackColorLostFocus = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(233, 164);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pbxGif);
            ForeColorEnter = Color.FromArgb(45, 60, 190);
            ForeColorLostFocus = Color.FromArgb(45, 60, 100);
            Name = "FormLoading";
            TopMost = true;
            Controls.SetChildIndex(pnlTitulo, 0);
            Controls.SetChildIndex(pnlInferior, 0);
            Controls.SetChildIndex(pnlLateralDerecha, 0);
            Controls.SetChildIndex(pnlLateralIzquierdo, 0);
            Controls.SetChildIndex(pbxGif, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            pnlTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbxGif).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private PictureBox pbxGif;
    }
}