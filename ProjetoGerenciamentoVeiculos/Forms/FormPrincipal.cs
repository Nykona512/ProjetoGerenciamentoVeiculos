namespace ProjetoGerenciamentoVeiculos.Forms;

public partial class FormPrincipal : Form
{
    public FormPrincipal()
    {
        InitializeComponent();
    }

    private void btnMarcas_Click(object? sender, EventArgs e)
    {
        using var tela = new FormMarcas();
        tela.ShowDialog(this);
    }

    private void btnVeiculos_Click(object? sender, EventArgs e)
    {
        using var tela = new FormVeiculos();
        tela.ShowDialog(this);
    }
}
