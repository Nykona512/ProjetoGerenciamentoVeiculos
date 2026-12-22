namespace ProjetoGerenciamentoVeiculos.Forms
{
    partial class FormVeiculos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblStatus = new Label();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            lblModelo = new Label();
            txtModelo = new TextBox();
            lblAno = new Label();
            txtAno = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblMarca = new Label();
            cmbMarca = new ComboBox();
            btnCadastrar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            btnAtualizar = new Button();
            dgvVeiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).BeginInit();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(23, 45, 70);
            lblTitulo.Location = new Point(18, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.AutoSize = true;
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Novo veículo";
            //
            // lblStatus
            //
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = Color.FromArgb(34, 88, 95);
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            lblStatus.AutoEllipsis = true;
            lblStatus.UseMnemonic = false;
            lblStatus.Location = new Point(230, 16);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(592, 30);
            lblStatus.TabIndex = 1;
            //
            // lblPlaca
            //
            lblPlaca.Location = new Point(20, 62);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.AutoSize = true;
            lblPlaca.TabIndex = 2;
            lblPlaca.Text = "Placa";
            //
            // txtPlaca
            //
            txtPlaca.MaxLength = 10;
            txtPlaca.Font = new Font("Segoe UI", 10F);
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            txtPlaca.Location = new Point(22, 83);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(154, 25);
            txtPlaca.TabIndex = 3;
            //
            // lblModelo
            //
            lblModelo.Location = new Point(190, 62);
            lblModelo.Name = "lblModelo";
            lblModelo.AutoSize = true;
            lblModelo.TabIndex = 4;
            lblModelo.Text = "Modelo";
            //
            // txtModelo
            //
            txtModelo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtModelo.MaxLength = 100;
            txtModelo.Font = new Font("Segoe UI", 10F);
            txtModelo.Location = new Point(192, 83);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(510, 25);
            txtModelo.TabIndex = 5;
            //
            // lblAno
            //
            lblAno.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAno.Location = new Point(716, 62);
            lblAno.Name = "lblAno";
            lblAno.AutoSize = true;
            lblAno.TabIndex = 6;
            lblAno.Text = "Ano";
            //
            // txtAno
            //
            txtAno.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtAno.MaxLength = 4;
            txtAno.Font = new Font("Segoe UI", 10F);
            txtAno.Location = new Point(718, 83);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(104, 25);
            txtAno.TabIndex = 7;
            //
            // lblTipo
            //
            lblTipo.Location = new Point(20, 122);
            lblTipo.Name = "lblTipo";
            lblTipo.AutoSize = true;
            lblTipo.TabIndex = 8;
            lblTipo.Text = "Tipo";
            //
            // cmbTipo
            //
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Font = new Font("Segoe UI", 10F);
            cmbTipo.Items.AddRange(new object[] { "CARRO", "MOTO" });
            cmbTipo.Location = new Point(22, 143);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(154, 25);
            cmbTipo.TabIndex = 9;
            //
            // lblMarca
            //
            lblMarca.Location = new Point(190, 122);
            lblMarca.Name = "lblMarca";
            lblMarca.AutoSize = true;
            lblMarca.TabIndex = 10;
            lblMarca.Text = "Marca";
            //
            // cmbMarca
            //
            cmbMarca.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMarca.Font = new Font("Segoe UI", 10F);
            cmbMarca.DisplayMember = "Nome";
            cmbMarca.ValueMember = "Codigo";
            cmbMarca.Location = new Point(192, 143);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(630, 25);
            cmbMarca.TabIndex = 11;
            //
            // btnCadastrar
            //
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.FromArgb(23, 54, 86);
            btnCadastrar.Enabled = false;
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            btnCadastrar.Location = new Point(22, 194);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(110, 35);
            btnCadastrar.TabIndex = 12;
            btnCadastrar.Text = "&Cadastrar";
            //
            // btnAlterar
            //
            btnAlterar.FlatAppearance.BorderSize = 0;
            btnAlterar.FlatStyle = FlatStyle.Flat;
            btnAlterar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAlterar.ForeColor = Color.FromArgb(23, 54, 86);
            btnAlterar.Enabled = false;
            btnAlterar.UseVisualStyleBackColor = false;
            btnAlterar.Click += btnAlterar_Click;
            btnAlterar.Location = new Point(142, 194);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(100, 35);
            btnAlterar.TabIndex = 13;
            btnAlterar.Text = "&Alterar";
            //
            // btnExcluir
            //
            btnExcluir.FlatAppearance.BorderColor = Color.FromArgb(190, 203, 216);
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.FromArgb(160, 43, 43);
            btnExcluir.Enabled = false;
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            btnExcluir.Location = new Point(252, 194);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(100, 35);
            btnExcluir.TabIndex = 14;
            btnExcluir.Text = "&Excluir";
            //
            // btnLimpar
            //
            btnLimpar.FlatAppearance.BorderColor = Color.FromArgb(190, 203, 216);
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnLimpar.ForeColor = Color.FromArgb(23, 54, 86);
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            btnLimpar.Location = new Point(362, 194);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(100, 35);
            btnLimpar.TabIndex = 15;
            btnLimpar.Text = "&Limpar";
            //
            // btnAtualizar
            //
            btnAtualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAtualizar.FlatAppearance.BorderColor = Color.FromArgb(190, 203, 216);
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAtualizar.ForeColor = Color.FromArgb(23, 54, 86);
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            btnAtualizar.Location = new Point(694, 194);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(128, 35);
            btnAtualizar.TabIndex = 16;
            btnAtualizar.Text = "At&ualizar lista";
            //
            // dgvVeiculos
            //
            dgvVeiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVeiculos.AllowUserToAddRows = false;
            dgvVeiculos.AllowUserToDeleteRows = false;
            dgvVeiculos.AllowUserToResizeRows = false;
            dgvVeiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVeiculos.BackgroundColor = Color.FromArgb(246, 248, 251);
            dgvVeiculos.BorderStyle = BorderStyle.None;
            dgvVeiculos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVeiculos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvVeiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVeiculos.GridColor = Color.FromArgb(221, 229, 238);
            dgvVeiculos.MultiSelect = false;
            dgvVeiculos.ReadOnly = true;
            dgvVeiculos.RowHeadersVisible = false;
            dgvVeiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVeiculos.SelectionChanged += dgvVeiculos_SelectionChanged;
            dgvVeiculos.Location = new Point(22, 249);
            dgvVeiculos.Name = "dgvVeiculos";
            dgvVeiculos.Size = new Size(800, 277);
            dgvVeiculos.TabIndex = 17;
            //
            // FormVeiculos
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(844, 548);
            Controls.Add(dgvVeiculos);
            Controls.Add(btnAtualizar);
            Controls.Add(btnLimpar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnCadastrar);
            Controls.Add(cmbMarca);
            Controls.Add(lblMarca);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(txtAno);
            Controls.Add(lblAno);
            Controls.Add(txtModelo);
            Controls.Add(lblModelo);
            Controls.Add(txtPlaca);
            Controls.Add(lblPlaca);
            Controls.Add(lblStatus);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(730, 430);
            Name = "FormVeiculos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cadastro de veículos";
            Shown += FormVeiculos_Shown;
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblStatus;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Label lblModelo;
        private TextBox txtModelo;
        private Label lblAno;
        private TextBox txtAno;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblMarca;
        private ComboBox cmbMarca;
        private Button btnCadastrar;
        private Button btnAlterar;
        private Button btnExcluir;
        private Button btnLimpar;
        private Button btnAtualizar;
        private DataGridView dgvVeiculos;
    }
}
