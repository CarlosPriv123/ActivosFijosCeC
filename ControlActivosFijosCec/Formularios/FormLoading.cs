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
    public partial class FormLoading : FormBase
    {
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Action? Proceso { get; set; }

        public FormLoading(Action proceso)
        {
            InitializeComponent();
            if (proceso == null)
                throw new ArgumentNullException();
            Proceso = proceso;
        }

        public FormLoading()
        {
            InitializeComponent();
        }

        #region Formulario

        public override void FormBase_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (Proceso != null)
                Task.Factory.StartNew(Proceso).ContinueWith(p => { this.Close(); }, TaskScheduler.FromCurrentSynchronizationContext());
        }
        #endregion Formulario
    }
}
