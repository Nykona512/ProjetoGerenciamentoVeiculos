using ProjetoGerenciamentoVeiculos.Services;

namespace ProjetoGerenciamentoVeiculos.Tests;

[TestClass]
public class MarcaServiceTests
{
    [TestMethod]
    [DataRow("")]
    [DataRow(" \t ")]
    public async Task Cadastrar_RejeitaNomeEmBranco(string nome)
    {
        var erro = await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => new MarcaService().CadastrarAsync(nome));

        StringAssert.Contains(erro.Message, "nome");
    }

    [TestMethod]
    public async Task Alterar_RejeitaNomeComMaisDeCemCaracteres()
    {
        var nome = new string('A', 101);

        var erro = await Assert.ThrowsExactlyAsync<ArgumentException>(
            () => new MarcaService().AlterarAsync(1, nome));

        StringAssert.Contains(erro.Message, "100");
    }
}
