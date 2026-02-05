namespace ControlActivosFijosCec.Formularios
{
    partial class FormSubMenu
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
            tvwMenu = new TreeView();
            pnlTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // mLblTitulo
            // 
            mLblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            mLblTitulo.Dock = DockStyle.Top;
            mLblTitulo.Location = new Point(0, 0);
            mLblTitulo.Size = new Size(544, 21);
            // 
            // pnlTitulo
            // 
            pnlTitulo.Size = new Size(566, 21);
            // 
            // fbtnClose
            // 
            fbtnClose.FlatAppearance.BorderSize = 0;
            fbtnClose.Location = new Point(544, 0);
            fbtnClose.Size = new Size(22, 21);
            // 
            // pnlInferior
            // 
            pnlInferior.Location = new Point(0, 510);
            pnlInferior.Size = new Size(566, 2);
            // 
            // pnlLateralDerecha
            // 
            pnlLateralDerecha.Location = new Point(564, 21);
            pnlLateralDerecha.Size = new Size(2, 489);
            // 
            // pnlLateralIzquierdo
            // 
            pnlLateralIzquierdo.Location = new Point(0, 21);
            pnlLateralIzquierdo.Size = new Size(2, 489);
            // 
            // tvwMenu
            // 
            tvwMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tvwMenu.BackColor = Color.GhostWhite;
            tvwMenu.BorderStyle = BorderStyle.None;
            tvwMenu.Font = new Font("Microsoft Sans Serif", 9F);
            tvwMenu.ForeColor = Color.FromArgb(45, 60, 100);
            tvwMenu.ImageKey = "folder.png";
            tvwMenu.Indent = 24;
            tvwMenu.ItemHeight = 24;
            tvwMenu.LineColor = Color.FromArgb(45, 60, 100);
            tvwMenu.Location = new Point(2, 21);
            tvwMenu.Margin = new Padding(4, 10, 4, 3);
            tvwMenu.Name = "tvwMenu";
            tvwMenu.SelectedImageKey = "folder-open.png";
            tvwMenu.Size = new Size(562, 489);
            tvwMenu.TabIndex = 31;
            tvwMenu.DoubleClick += TvwMenu_DoubleClick;
            // 
            // FormSubMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColorEnter = Color.FromArgb(255, 255, 192);
            BackColorLostFocus = Color.FromArgb(255, 255, 255);
            ClientSize = new Size(566, 512);
            Controls.Add(tvwMenu);
            ForeColorEnter = Color.FromArgb(45, 60, 190);
            ForeColorLostFocus = Color.FromArgb(45, 60, 100);
            Name = "FormSubMenu";
            Shown += FormSubMenu_Shown;
            Controls.SetChildIndex(pnlTitulo, 0);
            Controls.SetChildIndex(pnlInferior, 0);
            Controls.SetChildIndex(pnlLateralDerecha, 0);
            Controls.SetChildIndex(pnlLateralIzquierdo, 0);
            Controls.SetChildIndex(tvwMenu, 0);
            pnlTitulo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public TreeView tvwMenu;
    }
}