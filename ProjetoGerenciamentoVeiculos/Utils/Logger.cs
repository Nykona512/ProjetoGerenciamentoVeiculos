using System.Diagnostics;

namespace ProjetoGerenciamentoVeiculos.Utils
{
    public static class Logger
    {
        public static void Registrar(Exception erro)
        {
            try
            {
                // Pasta local do usuário do Windows
                string pasta = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData
                    ),
                    "ProjetoGerenciamentoVeiculos",
                    "Logs"
                );

                // Cria a pasta na ocasião em que ela não exista
                Directory.CreateDirectory(pasta);

                string arquivo = Path.Combine(
                    pasta,
                    "erros.txt"
                );

                // Informações registradas
                string mensagem =
                    $"Data: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                    $"Erro: {erro}\n" +
                    "----------------------------------------\n";

                // Adiciona o erro ao arquivo
                File.AppendAllText(arquivo, mensagem);
            }
            catch (Exception ex)
            {
                // Evita que uma falha no log feche a aplicação
                Debug.WriteLine(
                    "Não foi possível registrar o erro: " + ex.Message
                );
            }
        }
    }
}
