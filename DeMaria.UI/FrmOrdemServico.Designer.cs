namespace DeMaria.UI
{
    partial class FrmOrdemServico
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
            this.pnlSalvar = new System.Windows.Forms.Panel();
            this.cmdCancelar = new System.Windows.Forms.Button();
            this.cmdSalvar = new System.Windows.Forms.Button();
            this.pnlOperacao = new System.Windows.Forms.Panel();
            this.cmdPesquisar = new System.Windows.Forms.Button();
            this.cmdExcluir = new System.Windows.Forms.Button();
            this.cmdAlterar = new System.Windows.Forms.Button();
            this.cmdIncluir = new System.Windows.Forms.Button();
            this.grbOrdemServico = new System.Windows.Forms.GroupBox();
            this.grbItens = new System.Windows.Forms.GroupBox();
            this.txtPercentualImpostoAplicado = new System.Windows.Forms.TextBox();
            this.txtValorUnitario = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.grdItens = new System.Windows.Forms.DataGridView();
            this.servicoId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.servicoNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valorUnitario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.percentualImpostoAplicado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valorTotalItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmdExcluirServico = new System.Windows.Forms.Button();
            this.cmdPesquisarServico = new System.Windows.Forms.Button();
            this.cmdIncluirServico = new System.Windows.Forms.Button();
            this.txtServicoNome = new System.Windows.Forms.TextBox();
            this.txtServicoId = new System.Windows.Forms.TextBox();
            this.cmdPesquisarCliente = new System.Windows.Forms.Button();
            this.txtClienteNome = new System.Windows.Forms.TextBox();
            this.txtVersao = new System.Windows.Forms.TextBox();
            this.txtValorTotal = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtObservacao = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDataConclusao = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDataAbertura = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtClienteId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grbPesquisa = new System.Windows.Forms.GroupBox();
            this.txtIdPesquisa = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlSalvar.SuspendLayout();
            this.pnlOperacao.SuspendLayout();
            this.grbOrdemServico.SuspendLayout();
            this.grbItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdItens)).BeginInit();
            this.grbPesquisa.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSalvar
            // 
            this.pnlSalvar.Controls.Add(this.cmdCancelar);
            this.pnlSalvar.Controls.Add(this.cmdSalvar);
            this.pnlSalvar.Enabled = false;
            this.pnlSalvar.Location = new System.Drawing.Point(350, 0);
            this.pnlSalvar.Name = "pnlSalvar";
            this.pnlSalvar.Size = new System.Drawing.Size(169, 44);
            this.pnlSalvar.TabIndex = 10;
            // 
            // cmdCancelar
            // 
            this.cmdCancelar.Location = new System.Drawing.Point(81, 11);
            this.cmdCancelar.Name = "cmdCancelar";
            this.cmdCancelar.Size = new System.Drawing.Size(75, 23);
            this.cmdCancelar.TabIndex = 7;
            this.cmdCancelar.Text = "Cancelar";
            this.cmdCancelar.UseVisualStyleBackColor = true;
            this.cmdCancelar.Click += new System.EventHandler(this.cmdCancelar_Click);
            // 
            // cmdSalvar
            // 
            this.cmdSalvar.Location = new System.Drawing.Point(0, 11);
            this.cmdSalvar.Name = "cmdSalvar";
            this.cmdSalvar.Size = new System.Drawing.Size(75, 23);
            this.cmdSalvar.TabIndex = 6;
            this.cmdSalvar.Text = "Salvar";
            this.cmdSalvar.UseVisualStyleBackColor = true;
            this.cmdSalvar.Click += new System.EventHandler(this.cmdSalvar_Click);
            // 
            // pnlOperacao
            // 
            this.pnlOperacao.Controls.Add(this.cmdPesquisar);
            this.pnlOperacao.Controls.Add(this.cmdExcluir);
            this.pnlOperacao.Controls.Add(this.cmdAlterar);
            this.pnlOperacao.Controls.Add(this.cmdIncluir);
            this.pnlOperacao.Location = new System.Drawing.Point(12, 0);
            this.pnlOperacao.Name = "pnlOperacao";
            this.pnlOperacao.Size = new System.Drawing.Size(330, 44);
            this.pnlOperacao.TabIndex = 9;
            // 
            // cmdPesquisar
            // 
            this.cmdPesquisar.Location = new System.Drawing.Point(243, 12);
            this.cmdPesquisar.Name = "cmdPesquisar";
            this.cmdPesquisar.Size = new System.Drawing.Size(75, 23);
            this.cmdPesquisar.TabIndex = 7;
            this.cmdPesquisar.Text = "Pesquisar";
            this.cmdPesquisar.UseVisualStyleBackColor = true;
            this.cmdPesquisar.Click += new System.EventHandler(this.cmdPesquisar_Click);
            // 
            // cmdExcluir
            // 
            this.cmdExcluir.Location = new System.Drawing.Point(162, 12);
            this.cmdExcluir.Name = "cmdExcluir";
            this.cmdExcluir.Size = new System.Drawing.Size(75, 23);
            this.cmdExcluir.TabIndex = 6;
            this.cmdExcluir.Text = "Excluir";
            this.cmdExcluir.UseVisualStyleBackColor = true;
            this.cmdExcluir.Click += new System.EventHandler(this.cmdExcluir_Click);
            // 
            // cmdAlterar
            // 
            this.cmdAlterar.Location = new System.Drawing.Point(81, 12);
            this.cmdAlterar.Name = "cmdAlterar";
            this.cmdAlterar.Size = new System.Drawing.Size(75, 23);
            this.cmdAlterar.TabIndex = 5;
            this.cmdAlterar.Text = "Alterar";
            this.cmdAlterar.UseVisualStyleBackColor = true;
            this.cmdAlterar.Click += new System.EventHandler(this.cmdAlterar_Click);
            // 
            // cmdIncluir
            // 
            this.cmdIncluir.Location = new System.Drawing.Point(0, 12);
            this.cmdIncluir.Name = "cmdIncluir";
            this.cmdIncluir.Size = new System.Drawing.Size(75, 23);
            this.cmdIncluir.TabIndex = 4;
            this.cmdIncluir.Text = "Incluir";
            this.cmdIncluir.UseVisualStyleBackColor = true;
            this.cmdIncluir.Click += new System.EventHandler(this.cmdIncluir_Click);
            // 
            // grbOrdemServico
            // 
            this.grbOrdemServico.Controls.Add(this.grbItens);
            this.grbOrdemServico.Controls.Add(this.cmdPesquisarCliente);
            this.grbOrdemServico.Controls.Add(this.txtClienteNome);
            this.grbOrdemServico.Controls.Add(this.txtVersao);
            this.grbOrdemServico.Controls.Add(this.txtValorTotal);
            this.grbOrdemServico.Controls.Add(this.label6);
            this.grbOrdemServico.Controls.Add(this.txtObservacao);
            this.grbOrdemServico.Controls.Add(this.label5);
            this.grbOrdemServico.Controls.Add(this.cmbStatus);
            this.grbOrdemServico.Controls.Add(this.label4);
            this.grbOrdemServico.Controls.Add(this.txtDataConclusao);
            this.grbOrdemServico.Controls.Add(this.label3);
            this.grbOrdemServico.Controls.Add(this.txtDataAbertura);
            this.grbOrdemServico.Controls.Add(this.label7);
            this.grbOrdemServico.Controls.Add(this.txtClienteId);
            this.grbOrdemServico.Controls.Add(this.label2);
            this.grbOrdemServico.Controls.Add(this.txtId);
            this.grbOrdemServico.Controls.Add(this.label1);
            this.grbOrdemServico.Location = new System.Drawing.Point(12, 70);
            this.grbOrdemServico.Name = "grbOrdemServico";
            this.grbOrdemServico.Size = new System.Drawing.Size(747, 544);
            this.grbOrdemServico.TabIndex = 11;
            this.grbOrdemServico.TabStop = false;
            this.grbOrdemServico.Text = "Ordem de Serviço";
            // 
            // grbItens
            // 
            this.grbItens.Controls.Add(this.txtPercentualImpostoAplicado);
            this.grbItens.Controls.Add(this.txtValorUnitario);
            this.grbItens.Controls.Add(this.label12);
            this.grbItens.Controls.Add(this.label11);
            this.grbItens.Controls.Add(this.txtQuantidade);
            this.grbItens.Controls.Add(this.label10);
            this.grbItens.Controls.Add(this.label9);
            this.grbItens.Controls.Add(this.grdItens);
            this.grbItens.Controls.Add(this.cmdExcluirServico);
            this.grbItens.Controls.Add(this.cmdPesquisarServico);
            this.grbItens.Controls.Add(this.cmdIncluirServico);
            this.grbItens.Controls.Add(this.txtServicoNome);
            this.grbItens.Controls.Add(this.txtServicoId);
            this.grbItens.Location = new System.Drawing.Point(16, 278);
            this.grbItens.Name = "grbItens";
            this.grbItens.Size = new System.Drawing.Size(687, 274);
            this.grbItens.TabIndex = 30;
            this.grbItens.TabStop = false;
            this.grbItens.Text = "Serviços";
            // 
            // txtPercentualImpostoAplicado
            // 
            this.txtPercentualImpostoAplicado.Location = new System.Drawing.Point(121, 84);
            this.txtPercentualImpostoAplicado.Name = "txtPercentualImpostoAplicado";
            this.txtPercentualImpostoAplicado.ReadOnly = true;
            this.txtPercentualImpostoAplicado.Size = new System.Drawing.Size(100, 20);
            this.txtPercentualImpostoAplicado.TabIndex = 36;
            // 
            // txtValorUnitario
            // 
            this.txtValorUnitario.Location = new System.Drawing.Point(121, 58);
            this.txtValorUnitario.Name = "txtValorUnitario";
            this.txtValorUnitario.ReadOnly = true;
            this.txtValorUnitario.Size = new System.Drawing.Size(100, 20);
            this.txtValorUnitario.TabIndex = 35;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(11, 87);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(108, 13);
            this.label12.TabIndex = 34;
            this.label12.Text = "Imposto Aplicado (%):";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(46, 61);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(73, 13);
            this.label11.TabIndex = 33;
            this.label11.Text = "Valor Unitário:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtQuantidade
            // 
            this.txtQuantidade.Location = new System.Drawing.Point(121, 110);
            this.txtQuantidade.Name = "txtQuantidade";
            this.txtQuantidade.ReadOnly = true;
            this.txtQuantidade.Size = new System.Drawing.Size(100, 20);
            this.txtQuantidade.TabIndex = 32;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(54, 113);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 13);
            this.label10.TabIndex = 31;
            this.label10.Text = "Quantidade:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(73, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(46, 13);
            this.label9.TabIndex = 30;
            this.label9.Text = "Serviço:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grdItens
            // 
            this.grdItens.AllowUserToAddRows = false;
            this.grdItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdItens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.servicoId,
            this.servicoNome,
            this.quantidade,
            this.valorUnitario,
            this.percentualImpostoAplicado,
            this.valorTotalItem});
            this.grdItens.Location = new System.Drawing.Point(0, 136);
            this.grdItens.Name = "grdItens";
            this.grdItens.Size = new System.Drawing.Size(674, 124);
            this.grdItens.TabIndex = 29;
            // 
            // servicoId
            // 
            this.servicoId.HeaderText = "Serviço";
            this.servicoId.Name = "servicoId";
            this.servicoId.ReadOnly = true;
            // 
            // servicoNome
            // 
            this.servicoNome.HeaderText = "Nome";
            this.servicoNome.Name = "servicoNome";
            this.servicoNome.ReadOnly = true;
            // 
            // quantidade
            // 
            this.quantidade.HeaderText = "Quantidade";
            this.quantidade.Name = "quantidade";
            this.quantidade.ReadOnly = true;
            // 
            // valorUnitario
            // 
            this.valorUnitario.HeaderText = "Valor Unitário";
            this.valorUnitario.Name = "valorUnitario";
            this.valorUnitario.ReadOnly = true;
            // 
            // percentualImpostoAplicado
            // 
            this.percentualImpostoAplicado.HeaderText = "Imposto Aplicado (%)";
            this.percentualImpostoAplicado.Name = "percentualImpostoAplicado";
            this.percentualImpostoAplicado.ReadOnly = true;
            // 
            // valorTotalItem
            // 
            this.valorTotalItem.HeaderText = "Valor Total";
            this.valorTotalItem.Name = "valorTotalItem";
            this.valorTotalItem.ReadOnly = true;
            // 
            // cmdExcluirServico
            // 
            this.cmdExcluirServico.Location = new System.Drawing.Point(599, 84);
            this.cmdExcluirServico.Name = "cmdExcluirServico";
            this.cmdExcluirServico.Size = new System.Drawing.Size(75, 23);
            this.cmdExcluirServico.TabIndex = 28;
            this.cmdExcluirServico.Text = "Excluir";
            this.cmdExcluirServico.UseVisualStyleBackColor = true;
            this.cmdExcluirServico.Click += new System.EventHandler(this.cmdExcluirServico_Click);
            // 
            // cmdPesquisarServico
            // 
            this.cmdPesquisarServico.Enabled = false;
            this.cmdPesquisarServico.Location = new System.Drawing.Point(227, 30);
            this.cmdPesquisarServico.Name = "cmdPesquisarServico";
            this.cmdPesquisarServico.Size = new System.Drawing.Size(62, 23);
            this.cmdPesquisarServico.TabIndex = 3;
            this.cmdPesquisarServico.Text = "Pesquisar";
            this.cmdPesquisarServico.UseVisualStyleBackColor = true;
            this.cmdPesquisarServico.Click += new System.EventHandler(this.cmdPesquisarServico_Click);
            // 
            // cmdIncluirServico
            // 
            this.cmdIncluirServico.Location = new System.Drawing.Point(518, 84);
            this.cmdIncluirServico.Name = "cmdIncluirServico";
            this.cmdIncluirServico.Size = new System.Drawing.Size(75, 23);
            this.cmdIncluirServico.TabIndex = 2;
            this.cmdIncluirServico.Text = "Incluir";
            this.cmdIncluirServico.UseVisualStyleBackColor = true;
            this.cmdIncluirServico.Click += new System.EventHandler(this.cmdIncluirServico_Click);
            // 
            // txtServicoNome
            // 
            this.txtServicoNome.Location = new System.Drawing.Point(295, 32);
            this.txtServicoNome.Name = "txtServicoNome";
            this.txtServicoNome.ReadOnly = true;
            this.txtServicoNome.Size = new System.Drawing.Size(379, 20);
            this.txtServicoNome.TabIndex = 1;
            // 
            // txtServicoId
            // 
            this.txtServicoId.Location = new System.Drawing.Point(121, 32);
            this.txtServicoId.Name = "txtServicoId";
            this.txtServicoId.ReadOnly = true;
            this.txtServicoId.Size = new System.Drawing.Size(100, 20);
            this.txtServicoId.TabIndex = 0;
            // 
            // cmdPesquisarCliente
            // 
            this.cmdPesquisarCliente.Enabled = false;
            this.cmdPesquisarCliente.Location = new System.Drawing.Point(251, 71);
            this.cmdPesquisarCliente.Name = "cmdPesquisarCliente";
            this.cmdPesquisarCliente.Size = new System.Drawing.Size(63, 23);
            this.cmdPesquisarCliente.TabIndex = 29;
            this.cmdPesquisarCliente.Text = "Pesquisar";
            this.cmdPesquisarCliente.UseVisualStyleBackColor = true;
            this.cmdPesquisarCliente.Click += new System.EventHandler(this.cmdPesquisarCliente_Click);
            // 
            // txtClienteNome
            // 
            this.txtClienteNome.Location = new System.Drawing.Point(320, 71);
            this.txtClienteNome.Name = "txtClienteNome";
            this.txtClienteNome.ReadOnly = true;
            this.txtClienteNome.Size = new System.Drawing.Size(383, 20);
            this.txtClienteNome.TabIndex = 28;
            this.txtClienteNome.TabStop = false;
            // 
            // txtVersao
            // 
            this.txtVersao.Location = new System.Drawing.Point(251, 37);
            this.txtVersao.Name = "txtVersao";
            this.txtVersao.Size = new System.Drawing.Size(100, 20);
            this.txtVersao.TabIndex = 25;
            this.txtVersao.Visible = false;
            // 
            // txtValorTotal
            // 
            this.txtValorTotal.Location = new System.Drawing.Point(145, 242);
            this.txtValorTotal.Name = "txtValorTotal";
            this.txtValorTotal.ReadOnly = true;
            this.txtValorTotal.Size = new System.Drawing.Size(144, 20);
            this.txtValorTotal.TabIndex = 24;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(78, 244);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Valor Total:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtObservacao
            // 
            this.txtObservacao.Location = new System.Drawing.Point(145, 208);
            this.txtObservacao.Name = "txtObservacao";
            this.txtObservacao.ReadOnly = true;
            this.txtObservacao.Size = new System.Drawing.Size(558, 20);
            this.txtObservacao.TabIndex = 22;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(71, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 13);
            this.label5.TabIndex = 21;
            this.label5.Text = "Observação:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Enabled = false;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Aberta",
            "Concluída",
            "Cancelada"});
            this.cmbStatus.Location = new System.Drawing.Point(145, 173);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(100, 21);
            this.cmbStatus.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(99, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Status:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDataConclusao
            // 
            this.txtDataConclusao.Location = new System.Drawing.Point(145, 139);
            this.txtDataConclusao.Name = "txtDataConclusao";
            this.txtDataConclusao.ReadOnly = true;
            this.txtDataConclusao.Size = new System.Drawing.Size(144, 20);
            this.txtDataConclusao.TabIndex = 18;
            this.txtDataConclusao.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(63, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "Concluída em:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDataAbertura
            // 
            this.txtDataAbertura.Location = new System.Drawing.Point(145, 105);
            this.txtDataAbertura.Name = "txtDataAbertura";
            this.txtDataAbertura.ReadOnly = true;
            this.txtDataAbertura.Size = new System.Drawing.Size(144, 20);
            this.txtDataAbertura.TabIndex = 16;
            this.txtDataAbertura.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(81, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Aberta em:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtClienteId
            // 
            this.txtClienteId.Location = new System.Drawing.Point(145, 71);
            this.txtClienteId.Name = "txtClienteId";
            this.txtClienteId.ReadOnly = true;
            this.txtClienteId.Size = new System.Drawing.Size(100, 20);
            this.txtClienteId.TabIndex = 12;
            this.txtClienteId.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(97, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Cliente:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(145, 37);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 10;
            this.txtId.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(96, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Código:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grbPesquisa
            // 
            this.grbPesquisa.Controls.Add(this.txtIdPesquisa);
            this.grbPesquisa.Controls.Add(this.label8);
            this.grbPesquisa.Location = new System.Drawing.Point(12, 72);
            this.grbPesquisa.Name = "grbPesquisa";
            this.grbPesquisa.Size = new System.Drawing.Size(636, 307);
            this.grbPesquisa.TabIndex = 12;
            this.grbPesquisa.TabStop = false;
            this.grbPesquisa.Text = "Pesquisar";
            this.grbPesquisa.Visible = false;
            // 
            // txtIdPesquisa
            // 
            this.txtIdPesquisa.Location = new System.Drawing.Point(75, 40);
            this.txtIdPesquisa.Name = "txtIdPesquisa";
            this.txtIdPesquisa.Size = new System.Drawing.Size(100, 20);
            this.txtIdPesquisa.TabIndex = 12;
            this.txtIdPesquisa.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(26, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 11;
            this.label8.Text = "Código:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmOrdemServico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(772, 624);
            this.Controls.Add(this.pnlSalvar);
            this.Controls.Add(this.pnlOperacao);
            this.Controls.Add(this.grbOrdemServico);
            this.Controls.Add(this.grbPesquisa);
            this.Name = "FrmOrdemServico";
            this.Text = "Ordens de Serviço";
            this.pnlSalvar.ResumeLayout(false);
            this.pnlOperacao.ResumeLayout(false);
            this.grbOrdemServico.ResumeLayout(false);
            this.grbOrdemServico.PerformLayout();
            this.grbItens.ResumeLayout(false);
            this.grbItens.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdItens)).EndInit();
            this.grbPesquisa.ResumeLayout(false);
            this.grbPesquisa.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSalvar;
        private System.Windows.Forms.Button cmdCancelar;
        private System.Windows.Forms.Button cmdSalvar;
        private System.Windows.Forms.Panel pnlOperacao;
        private System.Windows.Forms.Button cmdPesquisar;
        private System.Windows.Forms.Button cmdExcluir;
        private System.Windows.Forms.Button cmdAlterar;
        private System.Windows.Forms.Button cmdIncluir;
        private System.Windows.Forms.GroupBox grbOrdemServico;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtClienteId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDataAbertura;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDataConclusao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtObservacao;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtValorTotal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtVersao;
        private System.Windows.Forms.GroupBox grbPesquisa;
        private System.Windows.Forms.TextBox txtIdPesquisa;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtClienteNome;
        private System.Windows.Forms.Button cmdPesquisarCliente;
        private System.Windows.Forms.GroupBox grbItens;
        private System.Windows.Forms.DataGridView grdItens;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicoId;
        private System.Windows.Forms.DataGridViewTextBoxColumn servicoNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorUnitario;
        private System.Windows.Forms.DataGridViewTextBoxColumn percentualImpostoAplicado;
        private System.Windows.Forms.DataGridViewTextBoxColumn valorTotalItem;
        private System.Windows.Forms.Button cmdExcluirServico;
        private System.Windows.Forms.Button cmdPesquisarServico;
        private System.Windows.Forms.Button cmdIncluirServico;
        private System.Windows.Forms.TextBox txtServicoNome;
        private System.Windows.Forms.TextBox txtServicoId;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPercentualImpostoAplicado;
        private System.Windows.Forms.TextBox txtValorUnitario;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
    }
}