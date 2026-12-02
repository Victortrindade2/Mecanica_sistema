using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecanicaSistema_VTB
{
    public partial class Telainicial : Form
    {
        public Telainicial()
        {
            InitializeComponent();
        }

        private void estoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sobre sobre = new Sobre();

            this.Hide();

            sobre.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            cadCliente cadastro = new cadCliente();

            this.Hide();

            cadastro.ShowDialog();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cadCliente cadastro = new cadCliente();

            this.Hide();

            cadastro.ShowDialog();
        }

        private void btnFornecedor_Click(object sender, EventArgs e)
        {
            CadFornecedor fornecedor = new CadFornecedor();

            this.Hide();

            fornecedor.ShowDialog();
        }

        private void relatoriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadFornecedor fornecedor = new CadFornecedor();

            this.Hide();

            fornecedor.ShowDialog();
        }
    }
}
