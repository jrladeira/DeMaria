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
    public partial class FrmServico : Form
    {
        private readonly ServicoServico _servicoServico;
        private int _servicoId;
        private char _operacao;

        public FrmServico()
        {
            _servicoServico = new ServicoServico();

            InitializeComponent();
        }

        private void cmdIncluir_Click(object sender, EventArgs e)
        {
            _operacao = 'I';

            _servicoId = txtId.Text == "" ? 0 : Convert.ToInt32(txtId.Text);

            LimparCampos();

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            txtNome.ReadOnly = false;
            txtValorBase.ReadOnly = false;
            txtPercentualImposto.ReadOnly = false;

            txtNome.Focus();
        }

        private void cmdAlterar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
                return;

            _operacao = 'A';

            _servicoId = Convert.ToInt32(txtId.Text);

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            txtNome.ReadOnly = false;
            txtValorBase.ReadOnly = false;
            txtPercentualImposto.ReadOnly = false;
            cmbAtivo.Enabled = true;

            txtNome.Focus();
        }

        private void cmdExcluir_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
                return;

            pnlOperacao.Enabled = false;

            if (MessageBox.Show("Confirma a exclusão do serviço?", "Cliente - Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                var resposta = _servicoServico.Excluir(new ServicoExcluirRequisicao { Id = Convert.ToInt32(txtId.Text) });

                if (resposta.Sucesso)
                {
                    MessageBox.Show(resposta.Mensagem, "Serviço - Excluir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    LimparCampos();
                }
                else
                {
                    MessageBox.Show(resposta.Mensagem, "Serviço - Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            pnlOperacao.Enabled = true;
        }

        private void cmdPesquisar_Click(object sender, EventArgs e)
        {
            _operacao = 'P';

            grbServico.Visible = false;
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
                grbServico.Visible = true;
                grbPesquisa.Visible = false;

                cmdSalvar.Text = "Salvar";
            }
            else
            {
                txtNome.ReadOnly = true;
                txtValorBase.ReadOnly = true;
                txtPercentualImposto.ReadOnly = true;
                cmbAtivo.Enabled = false;

                LimparCampos();

                if (_servicoId != 0)
                {
                    var resposta = _servicoServico.BuscarPorId(new ServicoBuscarPorIdRequisicao { Id = _servicoId });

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
            if (!decimal.TryParse(txtValorBase.Text, out decimal valorBase))
            {
                MessageBox.Show("Informe um valor base vãlido!", "Serviço - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtPercentualImposto.Text, out decimal percentualImposto))
            {
                MessageBox.Show("Informe um percentual de imposto vãlido!", "Serviço - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _servicoServico.Incluir(new ServicoIncluirRequisicao
            {
                Nome = txtNome.Text,
                ValorBase = valorBase,
                PercentualImposto = percentualImposto
            });

            if (resposta.Sucesso)
            {
                txtNome.ReadOnly = true;
                txtValorBase.ReadOnly = true;
                txtPercentualImposto.ReadOnly = true;

                CarregarCampos(resposta.Valor);

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                MessageBox.Show(resposta.Mensagem, "Serviço - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Serviço - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Alterar()
        {
            if (!decimal.TryParse(txtValorBase.Text, out decimal valorBase))
            {
                MessageBox.Show("Informe um valor base vãlido!", "Serviço - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtPercentualImposto.Text, out decimal percentualImposto))
            {
                MessageBox.Show("Informe um percentual de imposto vãlido!", "Serviço - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _servicoServico.Alterar(new ServicoAlterarRequisicao
            {
                Id = Convert.ToInt32(txtId.Text),
                Nome = txtNome.Text,
                ValorBase = valorBase,
                PercentualImposto = percentualImposto,
                Ativo = cmbAtivo.SelectedIndex == 0 ? true : false
            });

            if (resposta.Sucesso)
            {
                txtNome.ReadOnly = true;
                txtValorBase.ReadOnly = true;
                txtPercentualImposto.ReadOnly = true;
                cmbAtivo.Enabled = false;

                CarregarCampos(resposta.Valor);

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                MessageBox.Show(resposta.Mensagem, "Serviço - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Serviço - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Pesquisar()
        {
            if (!int.TryParse(txtIdPesquisa.Text, out int servicoId))
            {
                MessageBox.Show("Informe um código válido!", "Serviço", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _servicoServico.BuscarPorId(new ServicoBuscarPorIdRequisicao { Id = servicoId });

            if (resposta.Sucesso)
            {
                CarregarCampos(resposta.Valor);

                grbServico.Visible = true;
                grbPesquisa.Visible = false;

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                cmdSalvar.Text = "Salvar";
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Serviço", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarCampos(ServicoResposta servico)
        {
            txtId.Text = servico.Id.ToString();
            txtNome.Text = servico.Nome;
            txtValorBase.Text = servico.ValorBase.ToString();
            txtPercentualImposto.Text = servico.PercentualImposto.ToString();
            cmbAtivo.SelectedIndex = servico.Ativo ? 0 : 1;
        }

        private void LimparCampos()
        {
            txtId.Text = "";
            txtNome.Text = "";
            txtValorBase.Text = "";
            txtPercentualImposto.Text = "";
            cmbAtivo.SelectedIndex = 0;
        }
    }
}
