using Npgsql;
using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Repositories;

namespace ProjetoGerenciamentoVeiculos.Services
{
    public class VeiculoService
    {
        private readonly VeiculoRepository repository;

        public VeiculoService()
        {
            repository = new VeiculoRepository();
        }

        // Validar os dados de um veículo
        private void Validar(Veiculo veiculo)
        {
            if (string.IsNullOrWhiteSpace(veiculo.Placa))
            {
                throw new ArgumentException("A placa é obrigatória.");
            }

            if (string.IsNullOrWhiteSpace(veiculo.Modelo))
            {
                throw new ArgumentException("O modelo é obrigatório.");
            }

            if (veiculo.Ano < 1950 || veiculo.Ano > DateTime.Now.Year)
            {
                throw new ArgumentException(
                    "O ano deve estar entre 1950 e o ano atual."
                );
            }

            if (veiculo.Marca == null || veiculo.Marca.Codigo <= 0)
            {
                throw new ArgumentException(
                    "Selecione uma marca válida."
                );
            }

            if (veiculo.Tipo != "CARRO" && veiculo.Tipo != "MOTO")
            {
                throw new ArgumentException(
                    "O tipo do veículo é inválido."
                );
            }
        }

        // Cadastrar veículo
        public void Cadastrar(Veiculo veiculo)
        {
            Validar(veiculo);

            veiculo.Placa = veiculo.Placa.Trim().ToUpper();
            veiculo.Modelo = veiculo.Modelo.Trim();

            try
            {
                repository.Inserir(veiculo);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                throw new InvalidOperationException(
                    "Já existe um veículo com essa placa.", ex
                );
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                throw new InvalidOperationException(
                    "A marca informada não existe.", ex
                );
            }
        }

        // Listar veículos
        public List<Veiculo> Listar()
        {
            return repository.Listar();
        }

        // Alterar veículo
        public void Alterar(Veiculo veiculo)
        {
            Validar(veiculo);

            veiculo.Placa = veiculo.Placa.Trim().ToUpper();
            veiculo.Modelo = veiculo.Modelo.Trim();

            try
            {
                bool alterou = repository.Alterar(veiculo);

                if (!alterou)
                {
                    throw new InvalidOperationException(
                        "Veículo não encontrado."
                    );
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                throw new InvalidOperationException(
                    "Já existe um veículo com essa placa.", ex
                );
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                throw new InvalidOperationException(
                    "A marca informada não existe.", ex
                );
            }
        }

        // Excluir veículo
        public void Excluir(int codigo)
        {
            bool excluiu = repository.Excluir(codigo);

            if (!excluiu)
            {
                throw new InvalidOperationException(
                    "Veículo não encontrado."
                );
            }
        }
    }
}
