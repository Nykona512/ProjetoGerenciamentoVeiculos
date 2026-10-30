using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;
using ProjetoGerenciamentoVeiculos.Utils;

namespace ProjetoGerenciamentoVeiculos.Forms
{
    public partial class FormMarcas : Form
    {
        private readonly MarcaService service = new MarcaService();

        // Guarda o código da marca selecionada na tabela
        private int? codigoSelecionado = null;

        public FormMarcas()
        {
            InitializeComponent();

            // Configura a tabela
            dgvMarcas.ReadOnly = true;
            dgvMarcas.AllowUserToAddRows = false;
            dgvMarcas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvMarcas.MultiSelect = false;
            dgvMarcas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Associa os botões aos seus métodos
            btnCadastrar.Click += btnCadastrar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnAtualizar.Click += btnAtualizar_Click;

            dgvMarcas.CellClick += dgvMarcas_CellClick;

            try
            {
                CarregarMarcas();
            }
            catch (Exception ex)
            {
                TratadorErros.Mostrar(ex);
            }
        }

        // Atualiza a tabela com as marcas do PostgreSQL
        private void CarregarMarcas()
        {
            dgvMarcas.DataSource = null;
            dgvMarcas.DataSource = service.Listar();

            dgvMarcas.ClearSelection();
        }

        // Limpa o campo e a seleção
        private void LimparCampos()
        {
            txtNome.Clear();
            codigoSelecionado = null;

            dgvMarcas.ClearSelection();
            txtNome.Focus();
        }

        // Cadastrar uma nova marca
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                service.Cadastrar(txtNome.Text);

                MessageBox.Show("Marca cadastrada com sucesso!");

                CarregarMarcas();
                LimparCampos();
            }
            catch (Exception ex)
            {
                TratadorErros.Mostrar(ex);
            }
        }

        // Alterar uma marca existente
        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (codigoSelecionado == null)
            {
                MessageBox.Show("Selecione uma marca primeiro.");
                return;
            }

            try
            {
                service.Alterar(
                    codigoSelecionado.Value,
                    txtNome.Text
                );

                MessageBox.Show("Marca alterada com sucesso!");

                CarregarMarcas();
                LimparCampos();
            }
            catch (Exception ex)
            {
                TratadorErros.Mostrar(ex);
            }
        }

        // Excluir a marca selecionada
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (codigoSelecionado == null)
            {
                MessageBox.Show("Selecione uma marca primeiro.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir esta marca?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                service.Excluir(codigoSelecionado.Value);

                MessageBox.Show("Marca excluída com sucesso!");

                CarregarMarcas();
                LimparCampos();
            }
            catch (Exception ex)
            {
                TratadorErros.Mostrar(ex);
            }
        }

        // Limpar
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // Atualizar a tabela
        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try
            {
                CarregarMarcas();
                LimparCampos();
            }
            catch (Exception ex)
            {
                TratadorErros.Mostrar(ex);
            }
        }

        // Selecionar uma marca ao clicar na tabela
        private void dgvMarcas_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Marca? marca =
                dgvMarcas.Rows[e.RowIndex].DataBoundItem as Marca;

            if (marca == null)
            {
                return;
            }

            codigoSelecionado = marca.Codigo;
            txtNome.Text = marca.Nome;
        }
    }
}
