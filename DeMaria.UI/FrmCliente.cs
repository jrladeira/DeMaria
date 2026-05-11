using DeMaria.Aplicacao.DTOs.Cliente;
using DeMaria.Aplicacao.Servicos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeMaria.UI
{
    public partial class FrmCliente : Form
    {
        private readonly ClienteServico _clienteServico;
        private int _clienteId;
        private char _operacao;

        public FrmCliente()
        {
            _clienteServico = new ClienteServico();

            InitializeComponent();
        }

        private void cmdIncluir_Click(object sender, EventArgs e)
        {
            _operacao = 'I';

            _clienteId = txtId.Text == "" ? 0 : Convert.ToInt32(txtId.Text);

            LimparCampos();

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            txtNome.ReadOnly = false;
            txtDocumento.ReadOnly = false;
            cmbTipo.Enabled = true;
            txtEmail.ReadOnly = false;
            txtTelefone.ReadOnly = false;

            txtNome.Focus();
        }

        private void cmdAlterar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
                return;

            _operacao = 'A';

            _clienteId = Convert.ToInt32(txtId.Text);

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            txtNome.ReadOnly = false;
            txtDocumento.ReadOnly = false;
            cmbTipo.Enabled = true;
            txtEmail.ReadOnly = false;
            txtTelefone.ReadOnly = false;
            cmbAtivo.Enabled = true;

            txtNome.Focus();
        }

        private void cmdExcluir_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
                return;

            pnlOperacao.Enabled = false;

            if (MessageBox.Show("Confirma a exclusão do cliente?","Cliente - Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                var resposta = _clienteServico.Excluir(new ClienteExcluirRequisicao { Id = Convert.ToInt32(txtId.Text) });

                if (resposta.Sucesso)
                {
                    MessageBox.Show(resposta.Mensagem, "Cliente - Excluir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    LimparCampos();
                }
                else
                {
                    MessageBox.Show(resposta.Mensagem, "Cliente - Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            pnlOperacao.Enabled = true;
        }

        private void cmdPesquisar_Click(object sender, EventArgs e)
        {
            _operacao = 'P';

            grbCliente.Visible = false;
            grbPesquisa.Visible = true;

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            cmdSalvar.Text = "Pesquisar";

            txtIdPesquisa.Focus();
        }

        private void cmdSalvar_Click(object sender, EventArgs e)
        {
            switch (_operacao)
            {
                case 'I':
                    Incluir();
                    break;
                case 'A':
                    Alterar();
                    break;
                case 'P':
                    Pesquisar();
                    break;
            }
        }

        private void cmdCancelar_Click(object sender, EventArgs e)
        {
            if (_operacao == 'P')
            {
                grbCliente.Visible = true;
                grbPesquisa.Visible = false;

                cmdSalvar.Text = "Salvar";
            }
            else
            {
                txtNome.ReadOnly = true;
                txtDocumento.ReadOnly = true;
                cmbTipo.Enabled = false;
                txtEmail.ReadOnly = true;
                txtTelefone.ReadOnly = true;
                cmbAtivo.Enabled = false;

                LimparCampos();

                if (_clienteId != 0)
                {
                    var resposta = _clienteServico.BuscarPorId(new ClienteBuscarPorIdRequisicao { Id = _clienteId });

                    if (resposta.Sucesso)
                    {
                        CarregarCampos(resposta.Valor);
                    }
                }
            }

            pnlOperacao.Enabled = true;
            pnlSalvar.Enabled = false;
        }

        private void Incluir()
        {
            var resposta = _clienteServico.Incluir(new ClienteIncluirRequisicao
            {
                Nome = txtNome.Text,
                Documento = txtDocumento.Text,
                Tipo = cmbTipo.SelectedIndex == 0 ? 'F' : 'J',
                Email = txtEmail.Text,
                Telefone = txtTelefone.Text
            });

            if (resposta.Sucesso)
            {
                txtNome.ReadOnly = true;
                txtDocumento.ReadOnly = true;
                cmbTipo.Enabled = false;
                txtEmail.ReadOnly = true;
                txtTelefone.ReadOnly = true;

                CarregarCampos(resposta.Valor);

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                MessageBox.Show(resposta.Mensagem, "Cliente - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Cliente - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Alterar()
        {
            var resposta = _clienteServico.Alterar(new ClienteAlterarRequisicao
            {
                Id = Convert.ToInt32(txtId.Text),
                Nome = txtNome.Text,
                Documento = txtDocumento.Text,
                Tipo = cmbTipo.SelectedIndex == 0 ? 'F' : 'J',
                Email = txtEmail.Text,
                Telefone = txtTelefone.Text,
                DataCadastro = Convert.ToDateTime(txtDataCadastro.Text),
                Ativo = cmbAtivo.SelectedIndex == 0 ? true : false
            });

            if (resposta.Sucesso)
            {
                txtNome.ReadOnly = true;
                txtDocumento.ReadOnly = true;
                cmbTipo.Enabled = false;
                txtEmail.ReadOnly = true;
                txtTelefone.ReadOnly = true;
                cmbAtivo.Enabled = false;

                CarregarCampos(resposta.Valor);

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                MessageBox.Show(resposta.Mensagem, "Cliente - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Cliente - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Pesquisar()
        {
            if (!int.TryParse(txtIdPesquisa.Text, out int clienteId))
            {
                MessageBox.Show("Informe um código válido!", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _clienteServico.BuscarPorId(new ClienteBuscarPorIdRequisicao { Id = clienteId });

            if (resposta.Sucesso)
            {
                CarregarCampos(resposta.Valor);

                grbCliente.Visible = true;
                grbPesquisa.Visible = false;

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                cmdSalvar.Text = "Salvar";
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarCampos(ClienteResposta cliente)
        {
            txtId.Text = cliente.Id.ToString();
            txtNome.Text = cliente.Nome.ToString();
            txtDocumento.Text = cliente.Documento.ToString();
            cmbTipo.SelectedIndex = cliente.Tipo == 'F' ? 0 : 1;
            txtEmail.Text = cliente.Email.ToString();
            txtTelefone.Text = cliente.Telefone.ToString();
            txtDataCadastro.Text = cliente.DataCadastro.ToString();
            cmbAtivo.SelectedIndex = cliente.Ativo ? 0 : 1;
        }

        private void LimparCampos()
        {
            txtId.Text = "";
            txtNome.Text = "";
            txtDocumento.Text = "";
            cmbTipo.SelectedIndex = 0;
            txtEmail.Text = "";
            txtTelefone.Text = "";
            txtDataCadastro.Text = "";
            cmbAtivo.SelectedIndex = 0;
        }
    }
}
