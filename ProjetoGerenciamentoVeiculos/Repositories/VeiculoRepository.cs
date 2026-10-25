using Npgsql;
using GerenciadorVeiculos.Data;
using ProjetoGerenciamentoVeiculos.Models;

namespace ProjetoGerenciamentoVeiculos.Repositories
{
    public class VeiculoRepository
    {
        // Inserir veículo
        public void Inserir(Veiculo veiculo)
        {
            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = @"
                INSERT INTO veiculo
                    (placa, modelo, ano, marca_codigo, tipo)
                VALUES
                    (@placa, @modelo, @ano, @marca, @tipo)
                RETURNING codigo";

            using var comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("placa", veiculo.Placa);
            comando.Parameters.AddWithValue("modelo", veiculo.Modelo);
            comando.Parameters.AddWithValue("ano", veiculo.Ano);
            comando.Parameters.AddWithValue("marca", veiculo.Marca.Codigo);
            comando.Parameters.AddWithValue("tipo", veiculo.Tipo);

            veiculo.Codigo = Convert.ToInt32(comando.ExecuteScalar());
        }

        // Listar veículos e suas marcas
        public List<Veiculo> Listar()
        {
            List<Veiculo> veiculos = new List<Veiculo>();

            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = @"
                SELECT
                    v.codigo,
                    v.placa,
                    v.modelo,
                    v.ano,
                    v.tipo,
                    m.codigo,
                    m.nome
                FROM veiculo v
                INNER JOIN marca m
                    ON v.marca_codigo = m.codigo
                ORDER BY v.codigo";

            using var comando = new NpgsqlCommand(sql, conexao);
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                string tipo = leitor.GetString(4);

                // Cria a classe derivada correspondente
                Veiculo veiculo;

                if (tipo == "CARRO")
                {
                    veiculo = new Carro();
                }
                else
                {
                    veiculo = new Moto();
                }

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

        // Alterar veículo
        public bool Alterar(Veiculo veiculo)
        {
            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = @"
                UPDATE veiculo
                SET placa = @placa,
                    modelo = @modelo,
                    ano = @ano,
                    marca_codigo = @marca,
                    tipo = @tipo
                WHERE codigo = @codigo";

            using var comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("codigo", veiculo.Codigo);
            comando.Parameters.AddWithValue("placa", veiculo.Placa);
            comando.Parameters.AddWithValue("modelo", veiculo.Modelo);
            comando.Parameters.AddWithValue("ano", veiculo.Ano);
            comando.Parameters.AddWithValue("marca", veiculo.Marca.Codigo);
            comando.Parameters.AddWithValue("tipo", veiculo.Tipo);

            return comando.ExecuteNonQuery() > 0;
        }

        // Excluir veículo
        public bool Excluir(int codigo)
        {
            using var conexao = ConexaoBanco.AbrirConexao();

            string sql = "DELETE FROM veiculo WHERE codigo = @codigo";

            using var comando = new NpgsqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("codigo", codigo);

            return comando.ExecuteNonQuery() > 0;
        }
    }
}
