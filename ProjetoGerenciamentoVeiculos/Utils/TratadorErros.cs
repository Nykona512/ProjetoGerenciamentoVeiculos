using Npgsql;

namespace ProjetoGerenciamentoVeiculos.Utils;

internal static class TratadorErros
{
    public static void Mostrar(Exception erro, IWin32Window? janela = null)
    {
        Logger.Registrar(erro);
        MessageBox.Show(janela, Mensagem(erro), "Gerenciamento de veículos",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static string Mensagem(Exception erro) => erro switch
    {
        PostgresException postgres => MensagemBanco(postgres),
        NpgsqlException or TimeoutException =>
            "Falha na comunicação com o banco. Verifique se o PostgreSQL está em execução e atualize a lista.",
        UnauthorizedAccessException or IOException =>
            "Não foi possível ler a configuração. Verifique o acesso ao arquivo .env.",
        ArgumentException or InvalidOperationException when erro.Source == typeof(TratadorErros).Assembly.GetName().Name =>
            erro.Message,
        _ => "Ocorreu um erro inesperado. Consulte o arquivo de log da aplicação."
    };

    private static string MensagemBanco(PostgresException erro) => erro.SqlState switch
    {
        PostgresErrorCodes.UniqueViolation when erro.ConstraintName == "ux_marca_nome" =>
            "Já existe uma marca com esse nome.",
        PostgresErrorCodes.UniqueViolation when erro.ConstraintName == "ux_veiculo_placa" =>
            "Já existe um veículo com essa placa.",
        PostgresErrorCodes.ForeignKeyViolation when erro.ConstraintName == "fk_veiculo_marca" =>
            "A marca selecionada não existe mais. Atualize a lista e escolha outra marca.",
        PostgresErrorCodes.CheckViolation when erro.ConstraintName is "ck_veiculo_ano_minimo" or "ck_veiculo_ano_maximo" =>
            "O ano deve estar entre 1950 e o ano atual.",
        PostgresErrorCodes.CheckViolation or PostgresErrorCodes.NotNullViolation =>
            "Confira os campos obrigatórios e os valores informados.",
        PostgresErrorCodes.StringDataRightTruncation =>
            "Um dos campos excede o tamanho permitido. Revise os dados.",
        PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification =>
            "O banco recusou o acesso. Confira o usuário e a senha no .env e reinicie o programa.",
        PostgresErrorCodes.InvalidCatalogName or PostgresErrorCodes.UndefinedTable =>
            "Banco ou tabelas não encontrados. Confira o .env e execute o script de criação do banco.",
        _ => "O banco não conseguiu concluir a operação. Consulte o arquivo de log da aplicação."
    };
}
