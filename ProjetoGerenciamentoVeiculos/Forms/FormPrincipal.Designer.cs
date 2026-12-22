namespace ProjetoGerenciamentoVeiculos.Forms
{
    partial class FormPrincipal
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
            lblResumo = new Label();
            btnMarcas = new Button();
            btnVeiculos = new Button();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(23, 45, 70);
            lblTitulo.Location = new Point(24, 22);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gerenciamento de veículos";
            //
            // lblResumo
            //
            lblResumo.AutoSize = true;
            lblResumo.Font = new Font("Segoe UI", 10F);
            lblResumo.ForeColor = Color.FromArgb(75, 91, 110);
            lblResumo.Location = new Point(26, 62);
            lblResumo.Name = "lblResumo";
            lblResumo.TabIndex = 1;
            lblResumo.Text = "Escolha o cadastro que deseja acessar.";
            //
            // btnMarcas
            //
            btnMarcas.BackColor = Color.FromArgb(22, 87, 150);
            btnMarcas.FlatAppearance.BorderSize = 0;
            btnMarcas.FlatStyle = FlatStyle.Flat;
            btnMarcas.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnMarcas.ForeColor = Color.White;
            btnMarcas.Location = new Point(28, 108);
            btnMarcas.Name = "btnMarcas";
            btnMarcas.Size = new Size(364, 48);
            btnMarcas.TabIndex = 2;
            btnMarcas.Text = "Gerenciar &marcas";
            btnMarcas.UseVisualStyleBackColor = false;
            btnMarcas.Click += btnMarcas_Click;
            //
            // btnVeiculos
            //
            btnVeiculos.BackColor = Color.FromArgb(22, 87, 150);
            btnVeiculos.FlatAppearance.BorderSize = 0;
            btnVeiculos.FlatStyle = FlatStyle.Flat;
            btnVeiculos.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnVeiculos.ForeColor = Color.White;
            btnVeiculos.Location = new Point(28, 168);
            btnVeiculos.Name = "btnVeiculos";
            btnVeiculos.Size = new Size(364, 48);
            btnVeiculos.TabIndex = 3;
            btnVeiculos.Text = "Gerenciar &veículos";
            btnVeiculos.UseVisualStyleBackColor = false;
            btnVeiculos.Click += btnVeiculos_Click;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 245);
            Controls.Add(btnVeiculos);
            Controls.Add(btnMarcas);
            Controls.Add(lblResumo);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciamento de veículos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblResumo;
        private Button btnMarcas;
        private Button btnVeiculos;
    }
}
