using Npgsql;
using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Repositories;

namespace ProjetoGerenciamentoVeiculos.Services
{
    public class MarcaService
    {
        private readonly MarcaRepository repository;

        public MarcaService()
        {
            repository = new MarcaRepository();
        }

        // Cadastrar marca
        public Marca Cadastrar(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException(
                    "O nome da marca é obrigatório."
                );
            }

            try
            {
                return repository.Inserir(nome.Trim());
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                throw new InvalidOperationException(
                    "Já existe uma marca com esse nome.", ex
                );
            }
        }

        // Listar marcas
        public List<Marca> Listar()
        {
            return repository.Listar();
        }

        // Alterar marca
        public void Alterar(int codigo, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException(
                    "O nome da marca é obrigatório."
                );
            }

            try
            {
                bool alterou = repository.Alterar(codigo, nome.Trim());

                if (!alterou)
                {
                    throw new InvalidOperationException(
                        "Marca não encontrada."
                    );
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                throw new InvalidOperationException(
                    "Já existe uma marca com esse nome.", ex
                );
            }
        }

        // Excluir marca
        public void Excluir(int codigo)
        {
            try
            {
                bool excluiu = repository.Excluir(codigo);

                if (!excluiu)
                {
                    throw new InvalidOperationException(
                        "Marca não encontrada."
                    );
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                throw new InvalidOperationException(
                    "Não é possível excluir uma marca que possui veículos.",
                    ex
                );
            }
        }
    }
}
