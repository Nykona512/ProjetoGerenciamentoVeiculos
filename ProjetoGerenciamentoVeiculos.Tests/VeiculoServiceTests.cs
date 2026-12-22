using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;

namespace ProjetoGerenciamentoVeiculos.Tests;

[TestClass]
public class VeiculoServiceTests
{
    private static Carro CarroValido() => new()
    {
        Placa = "ABC1D23",
        Modelo = "Corolla",
        Ano = 2022,
        Marca = new Marca { Codigo = 1, Nome = "Toyota" }
    };

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("12345678901")]
    public async Task Cadastrar_RejeitaPlacaVaziaOuLonga(string placa)
    {
        var carro = CarroValido();
        carro.Placa = placa;

        var erro = await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => new VeiculoService().CadastrarAsync(carro));

        StringAssert.Contains(erro.Message, "placa");
    }

    [TestMethod]
    public void Validar_RejeitaAnoAnteriorA1950()
    {
        var carro = CarroValido();
        carro.Ano = 1949;

        var erro = Assert.ThrowsExactly<ArgumentException>(() => VeiculoService.Validar(carro));

        StringAssert.Contains(erro.Message, "1950");
    }

    [TestMethod]
    public void Validar_RejeitaAnoFuturo()
    {
        var carro = CarroValido();
        carro.Ano = DateTime.Today.Year + 1;

        var erro = Assert.ThrowsExactly<ArgumentException>(() => VeiculoService.Validar(carro));

        StringAssert.Contains(erro.Message, "ano");
    }

    [TestMethod]
    public void Validar_Aceita1950EAnoAtual()
    {
        var carro = CarroValido();
        carro.Ano = 1950;
        VeiculoService.Validar(carro);

        carro.Ano = DateTime.Today.Year;
        VeiculoService.Validar(carro);
    }

    [TestMethod]
    public async Task Alterar_RejeitaModeloEmBranco()
    {
        var carro = CarroValido();
        carro.Codigo = 1;
        carro.Modelo = "  ";

        var erro = await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => new VeiculoService().AlterarAsync(carro));

        StringAssert.Contains(erro.Message, "modelo");
    }

    [TestMethod]
    public void Validar_RejeitaMarcaSemCodigo()
    {
        var carro = CarroValido();
        carro.Marca = new Marca();

        var erro = Assert.ThrowsExactly<ArgumentException>(() => VeiculoService.Validar(carro));

        StringAssert.Contains(erro.Message, "marca");
    }

    [TestMethod]
    public void Criar_UsaAClasseDoTipoEscolhido()
    {
        Assert.IsInstanceOfType<Carro>(Veiculo.Criar("CARRO"));
        Assert.IsInstanceOfType<Moto>(Veiculo.Criar("MOTO"));
        Assert.ThrowsExactly<ArgumentException>(() => Veiculo.Criar("OUTRO"));
    }
}
