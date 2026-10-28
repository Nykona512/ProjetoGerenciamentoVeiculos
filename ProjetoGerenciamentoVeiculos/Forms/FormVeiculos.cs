using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;
using ProjetoGerenciamentoVeiculos.Utils;

namespace ProjetoGerenciamentoVeiculos.Forms
{
    public partial class FormVeiculos : Form
    {
        private readonly MarcaService marcaService = new MarcaService();
        private readonly VeiculoService veiculoService = new VeiculoService();

        private List<Veiculo> veiculos = new List<Veiculo>();

        private int? codigoSelecionado = null;

        public FormVeiculos()
        {
            InitializeComponent();

            // Configura os campos de seleção
            cmbMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbTipo.Items.Add("CARRO");
            cmbTipo.Items.Add("MOTO");

            // Configura o ano permitido
            nudAno.Minimum = 1950;
            nudAno.Maximum = DateTime.Now.Year;
            nudAno.Value = DateTime.Now.Year;

            // Configura a tabela
            dgvVeiculos.ReadOnly = true;
            dgvVeiculos.AllowUserToAddRows = false;
            dgvVeiculos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVeiculos.MultiSelect = false;
            dgvVeiculos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Eventos dos botões
            btnCadastrar.Click += btnCadastrar_Click;
            btnAlterar.Click += btnAlterar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnAtualizar.Click += btnAtualizar_Click;

            // Evento da tabela
            dgvVeiculos.CellClick += dgvVeiculos_CellClick;

            // Carrega os dados quando a janela abrir
            Shown += FormVeiculos_Shown;
        }

        // Carregamento inicial
        private void FormVeiculos_Shown(object? sender, EventArgs e)
        {
            try
            {
                CarregarDados();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        // Atualiza marcas e veículos
        private void CarregarDados()
        {
            CarregarMarcas();
            CarregarVeiculos();
            LimparCampos();
        }

        // Busca as marcas no PostgreSQL
        private void CarregarMarcas()
        {
            cmbMarca.DataSource = null;

            cmbMarca.DisplayMember = "Nome";
            cmbMarca.ValueMember = "Codigo";

            cmbMarca.DataSource = marcaService.Listar();
        }

        // Busca os veículos e exibe na tabela
        private void CarregarVeiculos()
        {
            veiculos = veiculoService.Listar();

            dgvVeiculos.DataSource = null;

            dgvVeiculos.DataSource = veiculos.Select(v => new
            {
                v.Codigo,
                v.Placa,
                v.Modelo,
                v.Ano,
                Marca = v.Marca.Nome,
                v.Tipo
            }).ToList();

            dgvVeiculos.ClearSelection();
        }

        // Limpa a seleção atual
        private void LimparCampos()
        {
            codigoSelecionado = null;

            txtPlaca.Clear();
            txtModelo.Clear();

            nudAno.Value = DateTime.Now.Year;

            cmbMarca.SelectedIndex = -1;
            cmbTipo.SelectedIndex = 0;

            dgvVeiculos.ClearSelection();

            txtPlaca.Focus();
        }

        // Constrói um objeto Carro ou Moto
        private Veiculo CriarVeiculo()
        {
            Veiculo veiculo;

            string tipo = cmbTipo.SelectedItem?.ToString() ?? "";

            if (tipo == "CARRO")
            {
                veiculo = new Carro();
            }
            else if (tipo == "MOTO")
            {
                veiculo = new Moto();
            }
            else
            {
                throw new ArgumentException(
                    "Selecione o tipo do veículo."
                );
            }

            if (cmbMarca.SelectedItem is not Marca marca)
            {
                throw new ArgumentException(
                    "Selecione uma marca válida."
                );
            }

            veiculo.Codigo = codigoSelecionado ?? 0;
            veiculo.Placa = txtPlaca.Text;
            veiculo.Modelo = txtModelo.Text;
            veiculo.Ano = (int)nudAno.Value;
            veiculo.Marca = marca;

            return veiculo;
        }

        // Cadastrar
        private void btnCadastrar_Click(object? sender, EventArgs e)
        {
            try
            {
                Veiculo veiculo = CriarVeiculo();

                veiculoService.Cadastrar(veiculo);

                MessageBox.Show("Veículo cadastrado com sucesso!");

                CarregarVeiculos();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        // Alterar
        private void btnAlterar_Click(object? sender, EventArgs e)
        {
            if (codigoSelecionado == null)
            {
                MessageBox.Show("Selecione um veículo primeiro.");
                return;
            }

            try
            {
                Veiculo veiculo = CriarVeiculo();

                veiculoService.Alterar(veiculo);

                MessageBox.Show("Veículo alterado com sucesso!");

                CarregarVeiculos();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        // Excluir
        private void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (codigoSelecionado == null)
            {
                MessageBox.Show("Selecione um veículo primeiro.");
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir este veículo?",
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
                veiculoService.Excluir(codigoSelecionado.Value);

                MessageBox.Show("Veículo excluído com sucesso!");

                CarregarVeiculos();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        // Limpar
        private void btnLimpar_Click(object? sender, EventArgs e)
        {
            LimparCampos();
        }

        // Atualizar
        private void btnAtualizar_Click(object? sender, EventArgs e)
        {
            try
            {
                CarregarDados();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        // Selecionar um veículo da tabela
        private void dgvVeiculos_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int codigo = Convert.ToInt32(
                dgvVeiculos.Rows[e.RowIndex].Cells["Codigo"].Value
            );

            Veiculo? veiculo = veiculos.Find(
                v => v.Codigo == codigo
            );

            if (veiculo == null)
            {
                return;
            }

            codigoSelecionado = veiculo.Codigo;

            txtPlaca.Text = veiculo.Placa;
            txtModelo.Text = veiculo.Modelo;

            nudAno.Value = veiculo.Ano;

            cmbMarca.SelectedValue = veiculo.Marca.Codigo;
            cmbTipo.SelectedItem = veiculo.Tipo;
        }

        // Exibe mensagens de erro
        private void MostrarErro(Exception ex)
        {
            TratadorErros.Mostrar(ex);
        }
    }
}
