using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Repositories;

namespace ProjetoGerenciamentoVeiculos.Services;

public class MarcaService
{
    private readonly MarcaRepository repositorio = new();

    public Task<List<Marca>> ListarAsync() => repositorio.ListarAsync();

    public Task<Marca> CadastrarAsync(string nome) => repositorio.InserirAsync(ValidarNome(nome));

    public async Task AlterarAsync(int codigo, string nome)
    {
        if (!await repositorio.AlterarAsync(codigo, ValidarNome(nome)))
            throw new InvalidOperationException("Marca não encontrada. Atualize a lista.");
    }

    public async Task ExcluirAsync(int codigo)
    {
        if (!await repositorio.ExcluirAsync(codigo))
            throw new InvalidOperationException("Marca não encontrada. Atualize a lista.");
    }

    private static string ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Informe o nome da marca.");

        nome = nome.Trim();
        if (nome.Length > 100)
            throw new ArgumentException("Use até 100 caracteres para o nome da marca.");

        return nome;
    }
}
