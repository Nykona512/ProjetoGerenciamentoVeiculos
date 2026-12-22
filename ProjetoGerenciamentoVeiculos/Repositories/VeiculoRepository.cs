using Npgsql;
using ProjetoGerenciamentoVeiculos.Data;
using ProjetoGerenciamentoVeiculos.Models;

namespace ProjetoGerenciamentoVeiculos.Repositories;

internal class VeiculoRepository
{
    public async Task InserirAsync(Veiculo veiculo)
    {
        const string sql = """
            INSERT INTO veiculo (placa, modelo, ano, marca_codigo, tipo)
            VALUES (@placa, @modelo, @ano, @marca, @tipo)
            RETURNING codigo
            """;

        await using var comando = ConexaoBanco.CriarComando(sql);
        AdicionarParametros(comando, veiculo);
        veiculo.Codigo = Convert.ToInt32(await comando.ExecuteScalarAsync());
    }

    public async Task<List<Veiculo>> ListarAsync()
    {
        const string sql = """
            SELECT v.codigo, v.placa, v.modelo, v.ano, v.tipo, m.codigo, m.nome
            FROM veiculo v
            JOIN marca m ON m.codigo = v.marca_codigo
            ORDER BY v.codigo
            """;

        await using var comando = ConexaoBanco.CriarComando(sql);
        await using var leitor = await comando.ExecuteReaderAsync();
        var veiculos = new List<Veiculo>();

        while (await leitor.ReadAsync())
        {
            Veiculo veiculo = Veiculo.Criar(leitor.GetString(4));
            veiculo.Codigo = leitor.GetInt32(0);
            veiculo.Placa = leitor.GetString(1);
            veiculo.Modelo = leitor.GetString(2);
            veiculo.Ano = leitor.GetInt32(3);
            veiculo.Marca = new Marca
            {
                Codigo = leitor.GetInt32(5),
                Nome = leitor.GetString(6)
            };

            veiculos.Add(veiculo);
        }

        return veiculos;
    }

    public async Task<bool> AlterarAsync(Veiculo veiculo)
    {
        const string sql = """
            UPDATE veiculo
            SET placa = @placa, modelo = @modelo, ano = @ano, marca_codigo = @marca, tipo = @tipo
            WHERE codigo = @codigo
            """;

        await using var comando = ConexaoBanco.CriarComando(sql);
        AdicionarParametros(comando, veiculo);
        comando.Parameters.AddWithValue("codigo", veiculo.Codigo);
        return await comando.ExecuteNonQueryAsync() == 1;
    }

    public async Task<bool> ExcluirAsync(int codigo)
    {
        const string sql = "DELETE FROM veiculo WHERE codigo = @codigo";
        await using var comando = ConexaoBanco.CriarComando(sql);
        comando.Parameters.AddWithValue("codigo", codigo);
        return await comando.ExecuteNonQueryAsync() == 1;
    }

    private static void AdicionarParametros(NpgsqlCommand comando, Veiculo veiculo)
    {
        comando.Parameters.AddWithValue("placa", veiculo.Placa);
        comando.Parameters.AddWithValue("modelo", veiculo.Modelo);
        comando.Parameters.AddWithValue("ano", veiculo.Ano);
        comando.Parameters.AddWithValue("marca", veiculo.Marca.Codigo);
        comando.Parameters.AddWithValue("tipo", veiculo.Tipo);
    }
}
