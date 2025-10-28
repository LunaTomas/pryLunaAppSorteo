using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryLunaAppSorteo
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void txtCantidadParticipantes_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sorteo registrado con exito", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtNombreSorteo_TextChanged(object sender, EventArgs e)
        {
            dtpFechaSorteo.Enabled = true;
        }

        private void nudCantidadParticipantes_ValueChanged(object sender, EventArgs e)
        {
            btnRegistrar.Enabled = true;
        }

        private void dtpFechaSorteo_ValueChanged(object sender, EventArgs e)
        {
            nudCantidadParticipantes.Enabled = true;
        }
    }
}
