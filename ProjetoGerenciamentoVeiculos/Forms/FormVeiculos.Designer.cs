namespace ProjetoGerenciamentoVeiculos.Forms
{
    partial class FormVeiculos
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
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            txtModelo = new TextBox();
            lblModelo = new Label();
            lblAno = new Label();
            nudAno = new NumericUpDown();
            lblMarca = new Label();
            cmbMarca = new ComboBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            btnCadastrar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            btnAtualizar = new Button();
            dgvVeiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudAno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).BeginInit();
            SuspendLayout();
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(12, 30);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(35, 15);
            lblPlaca.TabIndex = 0;
            lblPlaca.Text = "Placa";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(12, 48);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(427, 23);
            txtPlaca.TabIndex = 1;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(445, 48);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(427, 23);
            txtModelo.TabIndex = 3;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(445, 30);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(48, 15);
            lblModelo.TabIndex = 2;
            lblModelo.Text = "Modelo";
            // 
            // lblAno
            // 
            lblAno.AutoSize = true;
            lblAno.Location = new Point(12, 93);
            lblAno.Name = "lblAno";
            lblAno.Size = new Size(29, 15);
            lblAno.TabIndex = 4;
            lblAno.Text = "Ano";
            // 
            // nudAno
            // 
            nudAno.Location = new Point(12, 111);
            nudAno.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudAno.Name = "nudAno";
            nudAno.Size = new Size(427, 23);
            nudAno.TabIndex = 5;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(445, 93);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 6;
            lblMarca.Text = "Marca";
            // 
            // cmbMarca
            // 
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(446, 111);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(427, 23);
            cmbMarca.TabIndex = 7;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(12, 155);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(31, 15);
            lblTipo.TabIndex = 8;
            lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(12, 173);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(860, 23);
            cmbTipo.TabIndex = 9;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(12, 211);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 10;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(93, 211);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(75, 23);
            btnAlterar.TabIndex = 11;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(174, 211);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 12;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(255, 211);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 13;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(336, 211);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 23);
            btnAtualizar.TabIndex = 14;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            // 
            // dgvVeiculos
            // 
            dgvVeiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVeiculos.Location = new Point(12, 240);
            dgvVeiculos.Name = "dgvVeiculos";
            dgvVeiculos.Size = new Size(860, 309);
            dgvVeiculos.TabIndex = 15;
            // 
            // FormVeiculos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(dgvVeiculos);
            Controls.Add(btnAtualizar);
            Controls.Add(btnLimpar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnCadastrar);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(cmbMarca);
            Controls.Add(lblMarca);
            Controls.Add(nudAno);
            Controls.Add(lblAno);
            Controls.Add(txtModelo);
            Controls.Add(lblModelo);
            Controls.Add(txtPlaca);
            Controls.Add(lblPlaca);
            Name = "FormVeiculos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Veículos";
            ((System.ComponentModel.ISupportInitialize)nudAno).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPlaca;
        private TextBox txtPlaca;
        private TextBox txtModelo;
        private Label lblModelo;
        private Label lblAno;
        private NumericUpDown nudAno;
        private Label lblMarca;
        private ComboBox cmbMarca;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Button btnCadastrar;
        private Button btnAlterar;
        private Button btnExcluir;
        private Button btnLimpar;
        private Button btnAtualizar;
        private DataGridView dgvVeiculos;
    }
}