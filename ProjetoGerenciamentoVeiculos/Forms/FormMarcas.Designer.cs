namespace ProjetoGerenciamentoVeiculos.Forms
{
    partial class FormMarcas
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
            lblNome = new Label();
            txtNome = new TextBox();
            btnCadastrar = new Button();
            this.btnAlterar = new Button();
            this.btnLimpar = new Button();
            this.btnExcluir = new Button();
            btnAtualizar = new Button();
            dgvMarcas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMarcas).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(11, 25);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(95, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome da marca:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(11, 43);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(744, 23);
            txtNome.TabIndex = 1;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(11, 72);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 2;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            // 
            // btnAlterar
            // 
            this.btnAlterar.Location = new Point(92, 72);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new Size(75, 23);
            this.btnAlterar.TabIndex = 3;
            this.btnAlterar.Text = "Alterar";
            this.btnAlterar.UseVisualStyleBackColor = true;
            this.btnAlterar.Click += this.btnAlterar_Click;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new Point(254, 72);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new Size(75, 23);
            this.btnLimpar.TabIndex = 4;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnExcluir
            // 
            this.btnExcluir.Location = new Point(173, 72);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new Size(75, 23);
            this.btnExcluir.TabIndex = 5;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(335, 72);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 23);
            btnAtualizar.TabIndex = 6;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            // 
            // dgvMarcas
            // 
            dgvMarcas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMarcas.Location = new Point(12, 115);
            dgvMarcas.Name = "dgvMarcas";
            dgvMarcas.Size = new Size(743, 323);
            dgvMarcas.TabIndex = 7;
            // 
            // FormMarcas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(dgvMarcas);
            Controls.Add(btnAtualizar);
            Controls.Add(this.btnExcluir);
            Controls.Add(this.btnLimpar);
            Controls.Add(this.btnAlterar);
            Controls.Add(btnCadastrar);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Name = "FormMarcas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Marcas";
            ((System.ComponentModel.ISupportInitialize)dgvMarcas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private TextBox txtNome;
        private Button btnCadastrar;
        private Button btnAlterar;
        private Button btnLimpar;
        private Button btnExcluir;
        private Button btnAtualizar;
        private DataGridView dgvMarcas;
    }
}
