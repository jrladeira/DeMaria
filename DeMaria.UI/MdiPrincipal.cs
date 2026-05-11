using DeMaria.Aplicacao.DTOs.Cliente;
using DeMaria.Aplicacao.DTOs.ItemOrdemServico;
using DeMaria.Aplicacao.DTOs.OrdemServico;
using DeMaria.Aplicacao.DTOs.Servico;
using DeMaria.Aplicacao.Servicos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeMaria.UI
{
    public partial class MdiPrincipal : Form
    {
        public MdiPrincipal()
        {
            InitializeComponent();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frmCliente = new FrmCliente
            {
                MdiParent = this
            };

            frmCliente.Show();
        }

        private void serviçoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frmServico = new FrmServico
            {
                MdiParent = this
            };

            frmServico.Show();
        }

        private void ordemDeServiçoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frmOrdemServico = new FrmOrdemServico
            {
                MdiParent = this
            };

            frmOrdemServico.Show();
        }
    }
}
