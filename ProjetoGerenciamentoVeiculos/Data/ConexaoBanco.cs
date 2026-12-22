using Npgsql;

namespace ProjetoGerenciamentoVeiculos.Data;

internal static class ConexaoBanco
{
    private static readonly Lazy<NpgsqlDataSource> Fonte = new(CriarFonte);

    public static NpgsqlCommand CriarComando(string sql) => Fonte.Value.CreateCommand(sql);

    private static NpgsqlDataSource CriarFonte()
    {
        var configuracoes = LerArquivoEnv();

        string Obter(string chave)
        {
            var valor = Environment.GetEnvironmentVariable(chave);
            if (string.IsNullOrWhiteSpace(valor))
                configuracoes.TryGetValue(chave, out valor);

            if (string.IsNullOrWhiteSpace(valor))
                throw new InvalidOperationException($"Defina {chave} no arquivo .env e reinicie o programa.");

            return valor;
        }

        if (!int.TryParse(Obter("VEICULOS_DB_PORT"), out int porta) || porta is < 1 or > 65535)
            throw new InvalidOperationException("Informe uma porta entre 1 e 65535 no .env e reinicie o programa.");

        var conexao = new NpgsqlConnectionStringBuilder
        {
            Host = Obter("VEICULOS_DB_HOST"),
            Port = porta,
            Database = Obter("VEICULOS_DB_NAME"),
            Username = Obter("VEICULOS_DB_USER"),
            Password = Obter("VEICULOS_DB_PASSWORD"),
            Timeout = 5,
            CommandTimeout = 15
        };

        return NpgsqlDataSource.Create(conexao.ConnectionString);
    }

    private static Dictionary<string, string> LerArquivoEnv()
    {
        var valores = new Dictionary<string, string>();
        var arquivo = Path.Combine(AppContext.BaseDirectory, ".env");

        // Durante o desenvolvimento, o executável fica em bin/<configuração>/<framework>.
        if (!File.Exists(arquivo))
        {
            for (var pasta = new DirectoryInfo(AppContext.BaseDirectory); pasta != null; pasta = pasta.Parent)
            {
                if (File.Exists(Path.Combine(pasta.FullName, "ProjetoGerenciamentoVeiculos.csproj")))
                {
                    arquivo = Path.Combine(pasta.FullName, ".env");
                    break;
                }
            }
        }

        if (!File.Exists(arquivo))
            return valores;

        foreach (string linha in File.ReadLines(arquivo))
        {
            string texto = linha.Trim();
            int separador = texto.IndexOf('=');
            if (texto.StartsWith('#') || separador <= 0)
                continue;

            string chave = texto[..separador].Trim();
            string valor = texto[(separador + 1)..].Trim();
            if (valor.Length >= 2 && valor[0] is '\'' or '"' && valor[^1] == valor[0])
                valor = valor[1..^1];

            valores[chave] = valor;
        }

        return valores;
    }
}
