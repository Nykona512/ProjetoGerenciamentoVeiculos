using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Repositories;

namespace ProjetoGerenciamentoVeiculos.Services;

public class VeiculoService
{
    private readonly VeiculoRepository repositorio = new();

    public static void Validar(Veiculo veiculo)
    {
        ArgumentNullException.ThrowIfNull(veiculo);

        if (string.IsNullOrWhiteSpace(veiculo.Placa))
            throw new ArgumentException("Informe a placa do veículo.");

        if (veiculo.Placa.Trim().Length > 10)
            throw new ArgumentException("Use até 10 caracteres para a placa.");

        if (string.IsNullOrWhiteSpace(veiculo.Modelo))
            throw new ArgumentException("Informe o modelo do veículo.");

        if (veiculo.Modelo.Trim().Length > 100)
            throw new ArgumentException("Use até 100 caracteres para o modelo.");

        if (veiculo.Ano < 1950 || veiculo.Ano > DateTime.Today.Year)
            throw new ArgumentException($"Informe um ano entre 1950 e {DateTime.Today.Year}.");

        if (veiculo.Marca is not { Codigo: > 0 })
            throw new ArgumentException("Selecione uma marca.");

        if (veiculo.Tipo is not ("CARRO" or "MOTO"))
            throw new ArgumentException("Selecione carro ou moto.");
    }

    public Task<List<Veiculo>> ListarAsync() => repositorio.ListarAsync();

    public Task CadastrarAsync(Veiculo veiculo)
    {
        PrepararParaGravacao(veiculo);
        return repositorio.InserirAsync(veiculo);
    }

    public async Task AlterarAsync(Veiculo veiculo)
    {
        PrepararParaGravacao(veiculo);
        if (!await repositorio.AlterarAsync(veiculo))
            throw new InvalidOperationException("Veículo não encontrado. Atualize a lista.");
    }

    public async Task ExcluirAsync(int codigo)
    {
        if (!await repositorio.ExcluirAsync(codigo))
            throw new InvalidOperationException("Veículo não encontrado. Atualize a lista.");
    }

    private static void PrepararParaGravacao(Veiculo veiculo)
    {
        Validar(veiculo);
        veiculo.Placa = veiculo.Placa.Trim().ToUpperInvariant();
        veiculo.Modelo = veiculo.Modelo.Trim();
    }
}
