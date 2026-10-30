
using Npgsql;

namespace GerenciadorVeiculos.Data
{
    public static class ConexaoBanco
    {
        private static readonly NpgsqlDataSource dataSource =
            NpgsqlDataSource.Create(CriarStringConexao());

        private static string CriarStringConexao()
        {
            // Busca as configurações no arquivo .env
            var configuracoes = LerArquivoEnv();

            string Obter(string nome)
            {
                // Variáveis do Windows têm prioridade
                string? valor = Environment.GetEnvironmentVariable(nome);

                if (!string.IsNullOrWhiteSpace(valor))
                    return valor;

                return configuracoes.TryGetValue(nome, out var resultado)
                    ? resultado
                    : "";
            }

            string host = Obter("VEICULOS_DB_HOST");
            string banco = Obter("VEICULOS_DB_NAME");
            string usuario = Obter("VEICULOS_DB_USER");
            string senha = Obter("VEICULOS_DB_PASSWORD");

            if (!int.TryParse(Obter("VEICULOS_DB_PORT"), out int porta)
                || porta < 1 || porta > 65535)
            {
                throw new InvalidOperationException(
                    "A porta do banco não está configurada corretamente.");
            }

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(banco) ||
                string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrEmpty(senha))
            {
                throw new InvalidOperationException(
                    "Configurações do banco incompletas. Verifique o .env.");
            }

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = host,
                Port = porta,
                Database = banco,
                Username = usuario,
                Password = senha
            };

            return builder.ConnectionString;
        }

        private static Dictionary<string, string> LerArquivoEnv()
        {
            var valores = new Dictionary<string, string>();

            // Procura o .env perto do executável.
            DirectoryInfo? pasta =
                new DirectoryInfo(AppContext.BaseDirectory);

            for (int i = 0; i < 4 && pasta != null; i++)
            {
                string arquivo = Path.Combine(pasta.FullName, ".env");

                if (File.Exists(arquivo))
                {
                    foreach (string linha in File.ReadAllLines(arquivo))
                    {
                        string texto = linha.Trim();

                        if (texto.Length == 0 || texto.StartsWith("#"))
                            continue;

                        int separador = texto.IndexOf('=');

                        if (separador <= 0)
                            continue;

                        string chave = texto[..separador].Trim();
                        string valor = texto[(separador + 1)..].Trim();

                        valores[chave] = valor;
                    }

                    break;
                }

                pasta = pasta.Parent;
            }

            return valores;
        }

        public static NpgsqlConnection AbrirConexao()
        {
            return dataSource.OpenConnection();
        }
    }
}
