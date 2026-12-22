using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;

namespace ProjetoGerenciamentoVeiculos.Forms;

public partial class FormMarcas : Form
{
    private readonly MarcaService servico = new();

    private Marca? MarcaSelecionada => dgvMarcas.SelectedRows.Count == 1
        ? dgvMarcas.SelectedRows[0].DataBoundItem as Marca
        : null;

    public FormMarcas()
    {
        InitializeComponent();
        Cadastro.ConfigurarTabela(dgvMarcas);
        LimparCampos();
    }

    private async void FormMarcas_Shown(object? sender, EventArgs e)
    {
        await Cadastro.ExecutarAsync(this, lblStatus, CarregarMarcasAsync);
        txtNome.Focus();
    }

    private async Task CarregarMarcasAsync()
    {
        dgvMarcas.DataSource = await servico.ListarAsync();
        var codigo = dgvMarcas.Columns[nameof(Marca.Codigo)]!;
        codigo.HeaderText = "Código";
        codigo.FillWeight = 25;
        LimparCampos();
    }

    private void LimparCampos()
    {
        dgvMarcas.ClearSelection();
        txtNome.Clear();
        lblTitulo.Text = "Nova marca";
        lblStatus.Text = dgvMarcas.Rows.Count == 0
            ? "Informe o nome para cadastrar a primeira marca."
            : "Selecione uma marca para alterar ou excluir.";
        Cadastro.DestacarBotao(btnCadastrar, true);
        Cadastro.DestacarBotao(btnAlterar, false);
        btnExcluir.Enabled = false;
    }

    private void dgvMarcas_SelectionChanged(object? sender, EventArgs e)
    {
        if (MarcaSelecionada is not Marca marca)
        {
            LimparCampos();
            return;
        }

        txtNome.Text = marca.Nome;
        lblTitulo.Text = $"Editar marca #{marca.Codigo}";
        lblStatus.Text = "Use Limpar para iniciar outro cadastro.";
        Cadastro.DestacarBotao(btnCadastrar, false);
        Cadastro.DestacarBotao(btnAlterar, true);
        btnExcluir.Enabled = true;
    }

    private async void btnCadastrar_Click(object? sender, EventArgs e)
    {
        await GravarAsync(() => servico.CadastrarAsync(txtNome.Text), "Marca cadastrada.");
    }

    private async void btnAlterar_Click(object? sender, EventArgs e)
    {
        if (MarcaSelecionada is Marca marca)
            await GravarAsync(() => servico.AlterarAsync(marca.Codigo, txtNome.Text), "Marca alterada.");
    }

    private async void btnExcluir_Click(object? sender, EventArgs e)
    {
        if (MarcaSelecionada is Marca marca && Cadastro.ConfirmarExclusao(this, $"a marca “{marca.Nome}”"))
            await GravarAsync(() => servico.ExcluirAsync(marca.Codigo), "Marca excluída.");
    }

    private async Task GravarAsync(Func<Task> gravar, string mensagem)
    {
        await Cadastro.ExecutarAsync(this, lblStatus, async () =>
        {
            await gravar();
            LimparCampos();
            lblStatus.Text = mensagem + " Atualize a lista.";
            await CarregarMarcasAsync();
            lblStatus.Text = mensagem;
        });
        txtNome.Focus();
    }

    private void btnLimpar_Click(object? sender, EventArgs e)
    {
        LimparCampos();
        txtNome.Focus();
    }

    private async void btnAtualizar_Click(object? sender, EventArgs e)
    {
        await Cadastro.ExecutarAsync(this, lblStatus, CarregarMarcasAsync);
        txtNome.Focus();
    }
}
