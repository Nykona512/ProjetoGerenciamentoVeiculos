using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;

namespace ProjetoGerenciamentoVeiculos.Forms;

public partial class FormVeiculos : Form
{
    private readonly MarcaService marcas = new();
    private readonly VeiculoService veiculos = new();

    private Veiculo? VeiculoSelecionado => dgvVeiculos.SelectedRows.Count == 1
        ? dgvVeiculos.SelectedRows[0].DataBoundItem as Veiculo
        : null;

    public FormVeiculos()
    {
        InitializeComponent();
        Cadastro.ConfigurarTabela(dgvVeiculos);
        LimparCampos();
    }

    private async void FormVeiculos_Shown(object? sender, EventArgs e)
    {
        await Cadastro.ExecutarAsync(this, lblStatus, CarregarDadosAsync);
        txtPlaca.Focus();
    }

    private async Task CarregarDadosAsync()
    {
        var listaMarcas = await marcas.ListarAsync();
        var listaVeiculos = await veiculos.ListarAsync();

        cmbMarca.DataSource = listaMarcas;
        dgvVeiculos.DataSource = listaVeiculos;
        var codigo = dgvVeiculos.Columns[nameof(Veiculo.Codigo)]!;
        codigo.HeaderText = "Código";
        codigo.FillWeight = 60;
        dgvVeiculos.Columns[nameof(Veiculo.Ano)]!.FillWeight = 60;
        dgvVeiculos.Columns[nameof(Veiculo.Modelo)]!.FillWeight = 160;
        LimparCampos();
    }

    private void LimparCampos()
    {
        dgvVeiculos.ClearSelection();
        txtPlaca.Clear();
        txtModelo.Clear();
        txtAno.Text = DateTime.Today.Year.ToString();
        cmbMarca.SelectedIndex = -1;
        cmbTipo.SelectedIndex = 0;
        lblTitulo.Text = "Novo veículo";
        lblStatus.Text = cmbMarca.Items.Count == 0
            ? "Cadastre uma marca no menu principal antes de incluir veículos."
            : "Preencha todos os campos para cadastrar um veículo.";
        Cadastro.DestacarBotao(btnCadastrar, cmbMarca.Items.Count > 0);
        Cadastro.DestacarBotao(btnAlterar, false);
        btnExcluir.Enabled = false;
    }

    private void dgvVeiculos_SelectionChanged(object? sender, EventArgs e)
    {
        if (VeiculoSelecionado is not Veiculo veiculo)
        {
            LimparCampos();
            return;
        }

        txtPlaca.Text = veiculo.Placa;
        txtModelo.Text = veiculo.Modelo;
        txtAno.Text = veiculo.Ano.ToString();
        cmbMarca.SelectedValue = veiculo.Marca.Codigo;
        cmbTipo.SelectedItem = veiculo.Tipo;
        lblTitulo.Text = $"Editar veículo #{veiculo.Codigo}";
        lblStatus.Text = "Use Limpar para iniciar outro cadastro.";
        Cadastro.DestacarBotao(btnCadastrar, false);
        Cadastro.DestacarBotao(btnAlterar, true);
        btnExcluir.Enabled = true;
    }

    private Veiculo LerCampos()
    {
        if (!int.TryParse(txtAno.Text, out int ano))
            throw new ArgumentException("Informe o ano com quatro dígitos.");

        if (cmbMarca.SelectedItem is not Marca marca)
            throw new ArgumentException("Selecione uma marca.");

        var veiculo = Veiculo.Criar(cmbTipo.Text);
        veiculo.Codigo = VeiculoSelecionado?.Codigo ?? 0;
        veiculo.Placa = txtPlaca.Text;
        veiculo.Modelo = txtModelo.Text;
        veiculo.Ano = ano;
        veiculo.Marca = marca;
        return veiculo;
    }

    private async void btnCadastrar_Click(object? sender, EventArgs e)
    {
        await GravarAsync(() => veiculos.CadastrarAsync(LerCampos()), "Veículo cadastrado.");
    }

    private async void btnAlterar_Click(object? sender, EventArgs e)
    {
        if (VeiculoSelecionado != null)
            await GravarAsync(() => veiculos.AlterarAsync(LerCampos()), "Veículo alterado.");
    }

    private async void btnExcluir_Click(object? sender, EventArgs e)
    {
        if (VeiculoSelecionado is Veiculo veiculo &&
            Cadastro.ConfirmarExclusao(this, $"o veículo de placa {veiculo.Placa}"))
            await GravarAsync(() => veiculos.ExcluirAsync(veiculo.Codigo), "Veículo excluído.");
    }

    private async Task GravarAsync(Func<Task> gravar, string mensagem)
    {
        await Cadastro.ExecutarAsync(this, lblStatus, async () =>
        {
            await gravar();
            LimparCampos();
            lblStatus.Text = mensagem + " Atualize a lista.";
            await CarregarDadosAsync();
            lblStatus.Text = mensagem;
        });
        txtPlaca.Focus();
    }

    private void btnLimpar_Click(object? sender, EventArgs e)
    {
        LimparCampos();
        txtPlaca.Focus();
    }

    private async void btnAtualizar_Click(object? sender, EventArgs e)
    {
        await Cadastro.ExecutarAsync(this, lblStatus, CarregarDadosAsync);
        txtPlaca.Focus();
    }
}
