namespace DeMaria.UI
{
    partial class FrmServico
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
            this.grbServico = new System.Windows.Forms.GroupBox();
            this.cmbAtivo = new System.Windows.Forms.ComboBox();
            this.txtPercentualImposto = new System.Windows.Forms.TextBox();
            this.txtValorBase = new System.Windows.Forms.TextBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grbPesquisa = new System.Windows.Forms.GroupBox();
            this.txtIdPesquisa = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlSalvar.SuspendLayout();
            this.pnlOperacao.SuspendLayout();
            this.grbServico.SuspendLayout();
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
            this.pnlSalvar.Size = new System.Drawing.Size(169, 43);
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
            this.pnlOperacao.Size = new System.Drawing.Size(330, 43);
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
            // grbServico
            // 
            this.grbServico.Controls.Add(this.cmbAtivo);
            this.grbServico.Controls.Add(this.txtPercentualImposto);
            this.grbServico.Controls.Add(this.txtValorBase);
            this.grbServico.Controls.Add(this.txtNome);
            this.grbServico.Controls.Add(this.txtId);
            this.grbServico.Controls.Add(this.label8);
            this.grbServico.Controls.Add(this.label4);
            this.grbServico.Controls.Add(this.label3);
            this.grbServico.Controls.Add(this.label2);
            this.grbServico.Controls.Add(this.label1);
            this.grbServico.Location = new System.Drawing.Point(13, 45);
            this.grbServico.Name = "grbServico";
            this.grbServico.Size = new System.Drawing.Size(583, 207);
            this.grbServico.TabIndex = 11;
            this.grbServico.TabStop = false;
            this.grbServico.Text = "Serviços";
            // 
            // cmbAtivo
            // 
            this.cmbAtivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAtivo.Enabled = false;
            this.cmbAtivo.FormattingEnabled = true;
            this.cmbAtivo.Items.AddRange(new object[] {
            "Sim",
            "Não"});
            this.cmbAtivo.Location = new System.Drawing.Point(109, 170);
            this.cmbAtivo.Name = "cmbAtivo";
            this.cmbAtivo.Size = new System.Drawing.Size(100, 21);
            this.cmbAtivo.TabIndex = 15;
            // 
            // txtPercentualImposto
            // 
            this.txtPercentualImposto.Location = new System.Drawing.Point(109, 135);
            this.txtPercentualImposto.Name = "txtPercentualImposto";
            this.txtPercentualImposto.ReadOnly = true;
            this.txtPercentualImposto.Size = new System.Drawing.Size(144, 20);
            this.txtPercentualImposto.TabIndex = 12;
            // 
            // txtValorBase
            // 
            this.txtValorBase.Location = new System.Drawing.Point(109, 100);
            this.txtValorBase.Name = "txtValorBase";
            this.txtValorBase.ReadOnly = true;
            this.txtValorBase.Size = new System.Drawing.Size(144, 20);
            this.txtValorBase.TabIndex = 10;
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(109, 66);
            this.txtNome.MaxLength = 100;
            this.txtNome.Name = "txtNome";
            this.txtNome.ReadOnly = true;
            this.txtNome.Size = new System.Drawing.Size(442, 20);
            this.txtNome.TabIndex = 9;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(109, 32);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 8;
            this.txtId.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(69, 172);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(34, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Ativo:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Imposto (%):";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Valor Base:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(65, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nome:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(60, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grbPesquisa
            // 
            this.grbPesquisa.Controls.Add(this.txtIdPesquisa);
            this.grbPesquisa.Controls.Add(this.label9);
            this.grbPesquisa.Location = new System.Drawing.Point(13, 45);
            this.grbPesquisa.Name = "grbPesquisa";
            this.grbPesquisa.Size = new System.Drawing.Size(583, 203);
            this.grbPesquisa.TabIndex = 12;
            this.grbPesquisa.TabStop = false;
            this.grbPesquisa.Text = "Pesquisa";
            this.grbPesquisa.Visible = false;
            // 
            // txtIdPesquisa
            // 
            this.txtIdPesquisa.Location = new System.Drawing.Point(109, 33);
            this.txtIdPesquisa.Name = "txtIdPesquisa";
            this.txtIdPesquisa.Size = new System.Drawing.Size(100, 20);
            this.txtIdPesquisa.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(60, 34);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(43, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Código:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmServico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(612, 261);
            this.Controls.Add(this.pnlSalvar);
            this.Controls.Add(this.pnlOperacao);
            this.Controls.Add(this.grbServico);
            this.Controls.Add(this.grbPesquisa);
            this.Name = "FrmServico";
            this.Text = "Serviços";
            this.pnlSalvar.ResumeLayout(false);
            this.pnlOperacao.ResumeLayout(false);
            this.grbServico.ResumeLayout(false);
            this.grbServico.PerformLayout();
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
        private System.Windows.Forms.GroupBox grbServico;
        private System.Windows.Forms.ComboBox cmbAtivo;
        private System.Windows.Forms.TextBox txtPercentualImposto;
        private System.Windows.Forms.TextBox txtValorBase;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grbPesquisa;
        private System.Windows.Forms.TextBox txtIdPesquisa;
        private System.Windows.Forms.Label label9;
    }
}