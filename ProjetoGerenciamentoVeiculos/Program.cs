using ProjetoGerenciamentoVeiculos.Forms;
using ProjetoGerenciamentoVeiculos.Utils;

namespace ProjetoGerenciamentoVeiculos;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => TratadorErros.Mostrar(e.Exception);
        try
        {
            Application.Run(new FormPrincipal());
        }
        catch (Exception erro)
        {
            TratadorErros.Mostrar(erro);
        }
    }
}
