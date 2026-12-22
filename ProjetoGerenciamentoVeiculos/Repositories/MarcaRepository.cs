using Npgsql;
using ProjetoGerenciamentoVeiculos.Data;
using ProjetoGerenciamentoVeiculos.Models;

namespace ProjetoGerenciamentoVeiculos.Repositories;

internal class MarcaRepository
{
    public async Task<Marca> InserirAsync(string nome)
    {
        const string sql = "INSERT INTO marca (nome) VALUES (@nome) RETURNING codigo";
        await using var comando = ConexaoBanco.CriarComando(sql);
        comando.Parameters.AddWithValue("nome", nome);

        int codigo = Convert.ToInt32(await comando.ExecuteScalarAsync());
        return new Marca { Codigo = codigo, Nome = nome };
    }

    public async Task<List<Marca>> ListarAsync()
    {
        const string sql = "SELECT codigo, nome FROM marca ORDER BY nome";
        await using var comando = ConexaoBanco.CriarComando(sql);
        await using var leitor = await comando.ExecuteReaderAsync();

        var marcas = new List<Marca>();
        while (await leitor.ReadAsync())
        {
            marcas.Add(new Marca
            {
                Codigo = leitor.GetInt32(0),
                Nome = leitor.GetString(1)
            });
        }

        return marcas;
    }

    public async Task<bool> AlterarAsync(int codigo, string nome)
    {
        const string sql = "UPDATE marca SET nome = @nome WHERE codigo = @codigo";
        await using var comando = ConexaoBanco.CriarComando(sql);
        comando.Parameters.AddWithValue("nome", nome);
        comando.Parameters.AddWithValue("codigo", codigo);
        return await comando.ExecuteNonQueryAsync() == 1;
    }

    public async Task<bool> ExcluirAsync(int codigo)
    {
        const string sql = "DELETE FROM marca WHERE codigo = @codigo";
        await using var comando = ConexaoBanco.CriarComando(sql);
        comando.Parameters.AddWithValue("codigo", codigo);
        try
        {
            return await comando.ExecuteNonQueryAsync() == 1;
        }
        catch (PostgresException erro) when (erro.SqlState == PostgresErrorCodes.ForeignKeyViolation &&
                                             erro.ConstraintName == "fk_veiculo_marca")
        {
            throw new InvalidOperationException(
                "Não é possível excluir esta marca enquanto houver veículos vinculados a ela.", erro);
        }
    }
}
