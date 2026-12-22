using System.Diagnostics;

namespace ProjetoGerenciamentoVeiculos.Utils;

internal static class Logger
{
    public static void Registrar(Exception erro)
    {
        try
        {
            var pasta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ProjetoGerenciamentoVeiculos", "Logs");

            Directory.CreateDirectory(pasta);
            File.AppendAllText(Path.Combine(pasta, "erros.txt"),
                $"[{DateTimeOffset.Now:dd/MM/yyyy HH:mm:ss zzz}] {erro}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (Exception falha)
        {
            // Uma falha ao gravar o arquivo não deve ocultar o erro original.
            Debug.WriteLine(falha);
        }
    }
}
