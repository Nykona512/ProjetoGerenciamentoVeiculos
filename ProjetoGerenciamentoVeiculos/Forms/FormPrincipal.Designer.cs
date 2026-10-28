namespace ProjetoGerenciamentoVeiculos.Forms
{
    partial class FormPrincipal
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
            btnTestarConexao = new Button();
            btnTestarMarcas = new Button();
            btnMarcas = new Button();
            btnTestarVeiculos = new Button();
            btnVeiculos = new Button();
            SuspendLayout();
            // 
            // btnTestarConexao
            // 
            btnTestarConexao.Location = new Point(12, 115);
            btnTestarConexao.Name = "btnTestarConexao";
            btnTestarConexao.Size = new Size(180, 40);
            btnTestarConexao.TabIndex = 0;
            btnTestarConexao.Text = "Testar conexão";
            btnTestarConexao.UseVisualStyleBackColor = true;
            btnTestarConexao.Click += btnTestarConexao_Click;
            // 
            // btnTestarMarcas
            // 
            btnTestarMarcas.Location = new Point(12, 161);
            btnTestarMarcas.Name = "btnTestarMarcas";
            btnTestarMarcas.Size = new Size(180, 40);
            btnTestarMarcas.TabIndex = 1;
            btnTestarMarcas.Text = "Testar marcas";
            btnTestarMarcas.UseVisualStyleBackColor = true;
            btnTestarMarcas.Click += btnTestarMarcas_Click;
            // 
            // btnMarcas
            // 
            btnMarcas.Location = new Point(12, 23);
            btnMarcas.Name = "btnMarcas";
            btnMarcas.Size = new Size(180, 40);
            btnMarcas.TabIndex = 2;
            btnMarcas.Text = "Gerenciar marcas";
            btnMarcas.UseVisualStyleBackColor = true;
            btnMarcas.Click += btnMarcas_Click;
            // 
            // btnTestarVeiculos
            // 
            btnTestarVeiculos.Location = new Point(12, 207);
            btnTestarVeiculos.Name = "btnTestarVeiculos";
            btnTestarVeiculos.Size = new Size(180, 40);
            btnTestarVeiculos.TabIndex = 3;
            btnTestarVeiculos.Text = "Testar veículos";
            btnTestarVeiculos.UseVisualStyleBackColor = true;
            btnTestarVeiculos.Click += btnTestarVeiculos_Click;
            // 
            // btnVeiculos
            // 
            btnVeiculos.Location = new Point(12, 69);
            btnVeiculos.Name = "btnVeiculos";
            btnVeiculos.Size = new Size(180, 40);
            btnVeiculos.TabIndex = 4;
            btnVeiculos.Text = "Gerenciar veículos";
            btnVeiculos.UseVisualStyleBackColor = true;
            btnVeiculos.Click += btnVeiculos_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVeiculos);
            Controls.Add(btnTestarVeiculos);
            Controls.Add(btnMarcas);
            Controls.Add(btnTestarMarcas);
            Controls.Add(btnTestarConexao);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            ResumeLayout(false);
        }

        #endregion

        private Button btnTestarConexao;
        private Button btnTestarMarcas;
        private Button btnMarcas;
        private Button btnTestarVeiculos;
        private Button btnVeiculos;
    }
}