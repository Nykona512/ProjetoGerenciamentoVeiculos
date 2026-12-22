namespace ProjetoGerenciamentoVeiculos.Forms
{
    partial class FormMarcas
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
            lblNome = new Label();
            txtNome = new TextBox();
            btnCadastrar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            btnAtualizar = new Button();
            dgvMarcas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMarcas).BeginInit();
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
            lblTitulo.Text = "Nova marca";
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
            lblStatus.Size = new Size(448, 30);
            lblStatus.TabIndex = 1;
            //
            // lblNome
            //
            lblNome.Location = new Point(20, 62);
            lblNome.Name = "lblNome";
            lblNome.AutoSize = true;
            lblNome.TabIndex = 2;
            lblNome.Text = "Nome da marca";
            //
            // txtNome
            //
            txtNome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNome.MaxLength = 100;
            txtNome.Font = new Font("Segoe UI", 10F);
            txtNome.Location = new Point(22, 83);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(656, 25);
            txtNome.TabIndex = 3;
            //
            // btnCadastrar
            //
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.FromArgb(23, 54, 86);
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            btnCadastrar.Location = new Point(22, 134);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(110, 35);
            btnCadastrar.TabIndex = 4;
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
            btnAlterar.Location = new Point(142, 134);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(100, 35);
            btnAlterar.TabIndex = 5;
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
            btnExcluir.Location = new Point(252, 134);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(100, 35);
            btnExcluir.TabIndex = 6;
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
            btnLimpar.Location = new Point(362, 134);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(100, 35);
            btnLimpar.TabIndex = 7;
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
            btnAtualizar.Location = new Point(550, 134);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(128, 35);
            btnAtualizar.TabIndex = 8;
            btnAtualizar.Text = "At&ualizar lista";
            //
            // dgvMarcas
            //
            dgvMarcas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMarcas.AllowUserToAddRows = false;
            dgvMarcas.AllowUserToDeleteRows = false;
            dgvMarcas.AllowUserToResizeRows = false;
            dgvMarcas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMarcas.BackgroundColor = Color.FromArgb(246, 248, 251);
            dgvMarcas.BorderStyle = BorderStyle.None;
            dgvMarcas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMarcas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMarcas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMarcas.GridColor = Color.FromArgb(221, 229, 238);
            dgvMarcas.MultiSelect = false;
            dgvMarcas.ReadOnly = true;
            dgvMarcas.RowHeadersVisible = false;
            dgvMarcas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMarcas.SelectionChanged += dgvMarcas_SelectionChanged;
            dgvMarcas.Location = new Point(22, 189);
            dgvMarcas.Name = "dgvMarcas";
            dgvMarcas.Size = new Size(656, 255);
            dgvMarcas.TabIndex = 9;
            //
            // FormMarcas
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(700, 466);
            Controls.Add(dgvMarcas);
            Controls.Add(btnAtualizar);
            Controls.Add(btnLimpar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAlterar);
            Controls.Add(btnCadastrar);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(lblStatus);
            Controls.Add(lblTitulo);
            MinimumSize = new Size(670, 370);
            Name = "FormMarcas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cadastro de marcas";
            Shown += FormMarcas_Shown;
            ((System.ComponentModel.ISupportInitialize)dgvMarcas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblStatus;
        private Label lblNome;
        private TextBox txtNome;
        private Button btnCadastrar;
        private Button btnAlterar;
        private Button btnExcluir;
        private Button btnLimpar;
        private Button btnAtualizar;
        private DataGridView dgvMarcas;
    }
}
