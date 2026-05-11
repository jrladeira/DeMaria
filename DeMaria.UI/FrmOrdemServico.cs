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
using static System.Windows.Forms.LinkLabel;

namespace DeMaria.UI
{
    public partial class FrmOrdemServico : Form
    {
        private readonly OrdemServicoServico _ordemServicoServico;
        private readonly ClienteServico _clienteServico;
        private readonly ServicoServico _servicoServico;
        private int _ordemServicoId;
        private char _operacao;

        public FrmOrdemServico()
        {
            _ordemServicoServico = new OrdemServicoServico();
            _clienteServico = new ClienteServico();
            _servicoServico = new ServicoServico();

            InitializeComponent();
        }

        private void cmdIncluir_Click(object sender, EventArgs e)
        {
            _operacao = 'I';

            _ordemServicoId = txtId.Text == "" ? 0 : Convert.ToInt32(txtId.Text);

            LimparCampos();

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            cmdPesquisarCliente.Enabled = true;

            txtClienteId.ReadOnly = false;
            txtObservacao.ReadOnly = false;

            txtServicoId.ReadOnly = false;
            txtQuantidade.ReadOnly = false;

            cmdPesquisarServico.Enabled = true;

            txtClienteId.Focus();
        }

        private void cmdAlterar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || cmbStatus.SelectedIndex > 0)
                return;

            _operacao = 'A';

            _ordemServicoId = Convert.ToInt32(txtId.Text);

            pnlOperacao.Enabled = false;
            pnlSalvar.Enabled = true;

            cmdPesquisarCliente.Enabled = true;

            txtClienteId.ReadOnly = false;
            cmbStatus.Enabled = true;
            txtObservacao.ReadOnly = false;

            txtServicoId.ReadOnly = false;
            txtQuantidade.ReadOnly = false;

            cmdPesquisarServico.Enabled = true;

            txtClienteId.Focus();
        }

        private void cmdExcluir_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || cmbStatus.SelectedIndex > 0)
                return;

            pnlOperacao.Enabled = false;

            if (MessageBox.Show("Confirma a exclusão da ordem de serviço?", "Cliente - Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                var resposta = _ordemServicoServico.Excluir(new OrdemServicoExcluirRequisicao
                {
                    Id = Convert.ToInt32(txtId.Text),
                    Versao = Convert.ToInt32(txtVersao.Text)
                });

                if (resposta.Sucesso)
                {
                    MessageBox.Show(resposta.Mensagem, "Ordem de Serviço - Excluir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    LimparCampos();
                }
                else
                {
                    MessageBox.Show(resposta.Mensagem, "Ordem de Serviço - Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            pnlOperacao.Enabled = true;
        }

        private void cmdPesquisar_Click(object sender, EventArgs e)
        {
            _operacao = 'P';

            grbOrdemServico.Visible = false;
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
                grbOrdemServico.Visible = true;
                grbPesquisa.Visible = false;

                cmdSalvar.Text = "Salvar";
            }
            else
            {
                txtClienteId.ReadOnly = true;
                cmbStatus.Enabled = false;
                txtObservacao.ReadOnly = true;

                cmdPesquisarCliente.Enabled = false;

                txtServicoId.ReadOnly = true;
                txtQuantidade.ReadOnly = true;

                cmdPesquisarServico.Enabled = false;

                LimparCampos();

                if (_ordemServicoId != 0)
                {
                    var resposta = _ordemServicoServico.BuscarPorId(new OrdemServicoBuscarPorIdRequisicao { Id = _ordemServicoId });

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
            var itens = new List<ItemOrdemServicoIncluirRequisicao>();

            for (int i = 0; i < grdItens.Rows.Count; i++)
            {
                itens.Add(new ItemOrdemServicoIncluirRequisicao
                {
                    ServicoId = Convert.ToInt32(grdItens.Rows[i].Cells[0].Value),
                    Quantidade = Convert.ToInt32(grdItens.Rows[i].Cells[2].Value),
                    ValorUnitario = Convert.ToDecimal(grdItens.Rows[i].Cells[3].Value),
                    PercentualImpostoAplicado = Convert.ToDecimal(grdItens.Rows[i].Cells[4].Value),
                    ServicoNome = grdItens.Rows[i].Cells[1].Value.ToString()
                });
            }

            var resposta = _ordemServicoServico.Incluir(new OrdemServicoIncluirRequisicao
            {
                ClienteId = Convert.ToInt32(txtClienteId.Text),
                Observacao = txtObservacao.Text,
                ClienteNome = txtClienteNome.Text,
                Itens = itens
            });

            if (resposta.Sucesso)
            {
                txtClienteId.ReadOnly = true;
                txtObservacao.ReadOnly = true;

                cmdPesquisarCliente.Enabled = false;

                txtServicoId.ReadOnly = true;
                txtQuantidade.ReadOnly = true;

                cmdPesquisarServico.Enabled = false;

                CarregarCampos(resposta.Valor);

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                MessageBox.Show(resposta.Mensagem, "Ordem de Serviço - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Ordem de Serviço - Incluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Alterar()
        {
            var itens = new List<ItemOrdemServicoAlterarRequisicao>();

            for (int i = 0; i < grdItens.Rows.Count; i++)
            {
                itens.Add(new ItemOrdemServicoAlterarRequisicao
                {
                    OrdemServicoId = Convert.ToInt32(txtId.Text),
                    ServicoId = Convert.ToInt32(grdItens.Rows[i].Cells[0].Value),
                    Quantidade = Convert.ToInt32(grdItens.Rows[i].Cells[2].Value),
                    ValorUnitario = Convert.ToDecimal(grdItens.Rows[i].Cells[3].Value),
                    PercentualImpostoAplicado = Convert.ToDecimal(grdItens.Rows[i].Cells[4].Value),
                    ServicoNome = grdItens.Rows[i].Cells[1].Value.ToString()
                });
            }

            var resposta = _ordemServicoServico.Alterar(new OrdemServicoAlterarRequisicao
            {
                Id = Convert.ToInt32(txtId.Text),
                ClienteId = Convert.ToInt32(txtClienteId.Text),
                DataAbertura = Convert.ToDateTime(txtDataAbertura.Text),
                Status = cmbStatus.SelectedIndex,
                Observacao = txtObservacao.Text,
                Versao = Convert.ToInt32(txtVersao.Text),
                ClienteNome = txtClienteNome.Text,
                Itens = itens
            });

            if (resposta.Sucesso)
            {
                txtClienteId.ReadOnly = true;
                cmbStatus.Enabled = false;
                txtObservacao.ReadOnly = true;

                cmdPesquisarCliente.Enabled = false;

                txtServicoId.ReadOnly = true;
                txtQuantidade.ReadOnly = true;

                cmdPesquisarServico.Enabled = false;

                CarregarCampos(resposta.Valor);

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                MessageBox.Show(resposta.Mensagem, "Ordem de Serviço - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Ordem de Serviço - Alterar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Pesquisar()
        {
            if (!int.TryParse(txtIdPesquisa.Text, out int ordemServicoId))
            {
                MessageBox.Show("Informe um código válido!", "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _ordemServicoServico.BuscarPorId(new OrdemServicoBuscarPorIdRequisicao { Id = ordemServicoId });

            if (resposta.Sucesso)
            {
                CarregarCampos(resposta.Valor);

                grbOrdemServico.Visible = true;
                grbPesquisa.Visible = false;

                pnlOperacao.Enabled = true;
                pnlSalvar.Enabled = false;

                cmdSalvar.Text = "Salvar";
            }
            else
            {
                MessageBox.Show(resposta.Mensagem, "Ordem de Serviço", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarCampos(OrdemServicoResposta ordemServico)
        {
            txtId.Text = ordemServico.Id.ToString();
            txtClienteId.Text = ordemServico.ClienteId.ToString();
            txtClienteNome.Text = ordemServico.ClienteNome;
            txtDataAbertura.Text = ordemServico.DataAbertura.ToString();
            txtDataConclusao.Text = ordemServico.DataConclusao.ToString();
            cmbStatus.SelectedIndex = ordemServico.Status;
            txtObservacao.Text = ordemServico.Observacao;
            txtValorTotal.Text = ordemServico.ValorTotal.ToString();
            txtVersao.Text = ordemServico.Versao.ToString();

            txtServicoId.Text = "";
            txtServicoNome.Text = "";
            txtQuantidade.Text = "";
            txtValorUnitario.Text = "";
            txtPercentualImpostoAplicado.Text = "";

            grdItens.Rows.Clear();

            foreach (var item in ordemServico.Itens)
            {
                var linha = grdItens.Rows.Add();

                grdItens.Rows[linha].Cells[0].Value = item.ServicoId.ToString();
                grdItens.Rows[linha].Cells[1].Value = item.ServicoNome;
                grdItens.Rows[linha].Cells[2].Value = item.Quantidade;
                grdItens.Rows[linha].Cells[3].Value = item.ValorUnitario;
                grdItens.Rows[linha].Cells[4].Value = item.PercentualImpostoAplicado;
                grdItens.Rows[linha].Cells[5].Value = item.ValorTotalItem;
            }
        }

        private void LimparCampos()
        {
            txtId.Text = "";
            txtClienteId.Text = "";
            txtClienteNome.Text = "";
            txtDataAbertura.Text = "";
            txtDataConclusao.Text = "";
            cmbStatus.SelectedIndex = 0;
            txtObservacao.Text = "";
            txtValorTotal.Text = "";
            txtVersao.Text = "";

            txtServicoId.Text = "";
            txtServicoNome.Text = "";
            txtQuantidade.Text = "";
            txtValorUnitario.Text = "";
            txtPercentualImpostoAplicado.Text = "";

            grdItens.Rows.Clear();
        }

        private void cmdPesquisarCliente_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtClienteId.Text, out int clienteId))
            {
                MessageBox.Show("Informe um código válido!", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _clienteServico.BuscarPorId(new ClienteBuscarPorIdRequisicao { Id = clienteId });

            if (resposta.Sucesso)
            {
                txtClienteNome.Text = resposta.Valor.Nome;
            }
            else
            {
                txtClienteNome.Text = "";

                MessageBox.Show(resposta.Mensagem, "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdExcluirServico_Click(object sender, EventArgs e)
        {
            if (grdItens.Rows.Count == 0 || grdItens.SelectedRows.Count == 0)
                return;

            txtValorTotal.Text = (Convert.ToDecimal(txtValorTotal.Text) - Convert.ToDecimal(grdItens.SelectedRows[0].Cells[5].Value)).ToString();

            grdItens.Rows.RemoveAt(grdItens.SelectedRows[0].Index);
        }

        private void cmdPesquisarServico_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtServicoId.Text, out int servicoId))
            {
                MessageBox.Show("Informe um código válido!", "Serviço", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resposta = _servicoServico.BuscarPorId(new ServicoBuscarPorIdRequisicao { Id = servicoId });

            if (resposta.Sucesso)
            {
                txtServicoNome.Text = resposta.Valor.Nome;
                txtValorUnitario.Text = resposta.Valor.ValorBase.ToString();
                txtPercentualImpostoAplicado.Text = resposta.Valor.PercentualImposto.ToString();
            }
            else
            {
                txtServicoNome.Text = "";

                MessageBox.Show(resposta.Mensagem, "Serviço", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdIncluirServico_Click(object sender, EventArgs e)
        {
            var valorTotalItem = Convert.ToInt32(txtQuantidade.Text) * Convert.ToDecimal(txtValorUnitario.Text) * (1 + Convert.ToDecimal(txtPercentualImpostoAplicado.Text) / 100);

            if (txtValorTotal.Text == "")
            {
                txtValorTotal.Text = valorTotalItem.ToString();
            }
            else
            {
                txtValorTotal.Text = (Convert.ToDecimal(txtValorTotal.Text) + valorTotalItem).ToString();
            }

            var linha = grdItens.Rows.Add();

            grdItens.Rows[linha].Cells[0].Value = txtServicoId.Text;
            grdItens.Rows[linha].Cells[1].Value = txtServicoNome.Text;
            grdItens.Rows[linha].Cells[2].Value = txtQuantidade.Text;
            grdItens.Rows[linha].Cells[3].Value = txtValorUnitario.Text;
            grdItens.Rows[linha].Cells[4].Value = txtPercentualImpostoAplicado.Text;
            grdItens.Rows[linha].Cells[5].Value = valorTotalItem.ToString();

            txtServicoId.Text = "";
            txtServicoNome.Text = "";
            txtQuantidade.Text = "";
            txtValorUnitario.Text = "";
            txtPercentualImpostoAplicado.Text = "";
        }
    }
}
