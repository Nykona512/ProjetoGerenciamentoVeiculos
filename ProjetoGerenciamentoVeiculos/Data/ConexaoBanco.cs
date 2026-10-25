using Npgsql;

namespace GerenciadorVeiculos.Data
{
    public static class ConexaoBanco
    {
        private static readonly string connectionString =
            "Host=localhost;" +
            "Port=5438;" +
            "Database=gerenciador_veiculos;" +
            "Username=veiculos;" +
            "Password=dev123";

        private static readonly NpgsqlDataSource dataSource =
            NpgsqlDataSource.Create(connectionString);

        public static NpgsqlConnection AbrirConexao()
        {
            return dataSource.OpenConnection();
        }
    }
}
