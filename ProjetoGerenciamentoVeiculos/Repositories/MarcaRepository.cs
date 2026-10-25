using Npgsql;
using GerenciadorVeiculos.Data;
using ProjetoGerenciamentoVeiculos.Models;

namespace ProjetoGerenciamentoVeiculos.Repositories
{
    public class MarcaRepository
    {
        // Cadastrar uma marca
        public Marca Inserir(string nome)
        {
            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = "INSERT INTO marca (nome) " +
                         "VALUES (@nome) RETURNING codigo";

            using var comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("nome", nome);

            int codigo = Convert.ToInt32(comando.ExecuteScalar());

            return new Marca
            {
                Codigo = codigo,
                Nome = nome
            };
        }

        // Listar todas as marcas
        public List<Marca> Listar()
        {
            List<Marca> marcas = new List<Marca>();

            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = "SELECT codigo, nome FROM marca ORDER BY codigo";

            using var comando = new NpgsqlCommand(sql, conexao);
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                Marca marca = new Marca
                {
                    Codigo = leitor.GetInt32(0),
                    Nome = leitor.GetString(1)
                };

                marcas.Add(marca);
            }

            return marcas;
        }

        // Alterar o nome de uma marca
        public bool Alterar(int codigo, string nome)
        {
            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = "UPDATE marca SET nome = @nome " +
                         "WHERE codigo = @codigo";

            using var comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("nome", nome);
            comando.Parameters.AddWithValue("codigo", codigo);

            return comando.ExecuteNonQuery() > 0;
        }

        // Excluir uma marca
        public bool Excluir(int codigo)
        {
            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = "DELETE FROM marca WHERE codigo = @codigo";

            using var comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("codigo", codigo);

            return comando.ExecuteNonQuery() > 0;
        }
    }
}
