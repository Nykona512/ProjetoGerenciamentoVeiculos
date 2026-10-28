using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;

namespace ProjetoGerenciamentoVeiculos.Tests
{
    [TestClass]
    public class VeiculoServiceTests
    {
        // Teste 1: verificar placa obrigatória
        [TestMethod]
        public void Cadastrar_PlacaVazia_DeveGerarErro()
        {
            Veiculo carro = new Carro
            {
                Placa = "",
                Modelo = "Corolla",
                Ano = 2022,
                Marca = new Marca
                {
                    Codigo = 1,
                    Nome = "Toyota"
                }
            };

            VeiculoService service = new VeiculoService();

            Assert.ThrowsExactly<ArgumentException>(
                () => service.Cadastrar(carro)
            );
        }

        // Teste 2: verificar ano mínimo
        [TestMethod]
        public void Cadastrar_AnoInvalido_DeveGerarErro()
        {
            Veiculo carro = new Carro
            {
                Placa = "ABC1D23",
                Modelo = "Corolla",
                Ano = 1949,
                Marca = new Marca
                {
                    Codigo = 1,
                    Nome = "Toyota"
                }
            };

            VeiculoService service = new VeiculoService();

            Assert.ThrowsExactly<ArgumentException>(
                () => service.Cadastrar(carro)
            );
        }
    }
}
