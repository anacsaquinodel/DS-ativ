using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TwiceAA
{
    public partial class Sistema_T : Form
    {
        private System.Windows.Forms.Timer relogio = new System.Windows.Forms.Timer();

        public Sistema_T()
        {
            InitializeComponent();
        }

        private void Sistema_T_Load(object sender, EventArgs e)
        {

        }

        private void lbldata_Click(object sender, EventArgs e)
        {
            AtualizarDataHora();

            relogio.Interval = 1000;

            relogio.Tick += (sender, e) =>
            {
                AtualizarDataHora();
            };

            relogio.Start();
        }

              private void AtualizarDataHora()
        {
            lblDData.Text =
                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            relogio.Stop();
            relogio.Dispose();

            base.OnFormClosed(e);

        }
    }
}
