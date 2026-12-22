using ProjetoGerenciamentoVeiculos.Utils;

namespace ProjetoGerenciamentoVeiculos.Forms;

internal static class Cadastro
{
    public static void ConfigurarTabela(DataGridView tabela)
    {
        tabela.EnableHeadersVisualStyles = false;
        tabela.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(32, 57, 84);
        tabela.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tabela.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(32, 57, 84);
        tabela.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 230, 252);
        tabela.DefaultCellStyle.SelectionForeColor = Color.FromArgb(19, 49, 79);
        tabela.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
        tabela.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(243, 247, 251);
        tabela.RowTemplate.Height = tabela.Font.Height + 16;
        tabela.ColumnHeadersHeight = tabela.Font.Height + 20;
    }

    public static void DestacarBotao(Button botao, bool ativo)
    {
        botao.Enabled = ativo;
        botao.BackColor = ativo ? Color.FromArgb(22, 87, 150) : Color.FromArgb(235, 239, 244);
        botao.ForeColor = ativo ? Color.White : SystemColors.GrayText;
    }

    public static bool ConfirmarExclusao(Form tela, string item)
    {
        return MessageBox.Show(tela, $"Deseja excluir {item}?", "Confirmar exclusão",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    public static async Task ExecutarAsync(Form tela, Label status, Func<Task> acao)
    {
        if (!tela.Enabled)
            return;

        tela.Enabled = false;
        tela.UseWaitCursor = true;
        status.Text = "";
        try
        {
            await acao();
        }
        catch (Exception erro)
        {
            // Se a gravação já terminou, preserve o aviso de que só a lista ficou desatualizada.
            if (status.Text.Length == 0)
                status.Text = "Não foi possível concluir a operação.";

            tela.UseWaitCursor = false;
            TratadorErros.Mostrar(erro, tela);
        }
        finally
        {
            tela.UseWaitCursor = false;
            tela.Enabled = true;
        }
    }
}
