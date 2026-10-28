using GerenciadorVeiculos.Data;
using ProjetoGerenciamentoVeiculos.Models;
using ProjetoGerenciamentoVeiculos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoGerenciamentoVeiculos.Forms
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void btnTestarConexao_Click(object sender, EventArgs e)
        {
            try
            {
                using var conexao = ConexaoBanco.AbrirConexao();

                MessageBox.Show(
                    "Conexão com PostgreSQL realizada com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao conectar com o banco:\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnTestarMarcas_Click(object sender, EventArgs e)
        {
            try
            {
                MarcaService service = new MarcaService();

                // Nome único para evitar conflitos ao repetir o teste
                string nomeTeste = "MarcaTeste" + DateTime.Now.Ticks;

                // 1. Cadastrar
                var marca = service.Cadastrar(nomeTeste);

                // 2. Alterar
                service.Alterar(marca.Codigo, nomeTeste + "_Editada");

                // 3. Listar
                var marcas = service.Listar();

                bool encontrada = marcas.Exists(
                    m => m.Codigo == marca.Codigo
                );

                // 4. Excluir
                service.Excluir(marca.Codigo);

                MessageBox.Show(
                    $"Marca criada: {marca.Codigo}\n" +
                    $"Alteração realizada!\n" +
                    $"Encontrada na listagem: {encontrada}\n" +
                    $"Exclusão realizada!",
                    "Teste de marcas"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnMarcas_Click(object sender, EventArgs e)
        {
            using FormMarcas tela = new FormMarcas();

            tela.ShowDialog();
        }

        private void btnTestarVeiculos_Click(object sender, EventArgs e)
        {
            try
            {
                MarcaService marcaService = new MarcaService();
                VeiculoService veiculoService = new VeiculoService();

                // Criar uma marca temporária
                Marca marca = marcaService.Cadastrar(
                    "Marca Teste " + DateTime.Now.Ticks
                );

                // Criar um carro com placa aleatória
                Veiculo carro = new Carro
                {
                    Placa = "T" + Random.Shared.Next(100000, 999999),
                    Modelo = "Corolla",
                    Ano = 2022,
                    Marca = marca
                };

                // INSERT
                veiculoService.Cadastrar(carro);

                // SELECT
                List<Veiculo> veiculos = veiculoService.Listar();

                bool encontrado = veiculos.Exists(
                    v => v.Codigo == carro.Codigo
                );

                // UPDATE
                carro.Modelo = "Corolla Atualizado";
                veiculoService.Alterar(carro);

                // DELETE
                veiculoService.Excluir(carro.Codigo);

                // Excluir marca temporária
                marcaService.Excluir(marca.Codigo);

                MessageBox.Show(
                    $"Veículo cadastrado: {carro.Codigo}\n" +
                    $"Tipo: {carro.Tipo}\n" +
                    $"Encontrado na listagem: {encontrado}\n" +
                    "Alteração realizada!\n" +
                    "Exclusão realizada!",
                    "Teste de veículos"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnVeiculos_Click(object sender, EventArgs e)
        {
            using FormVeiculos tela = new FormVeiculos();

            tela.ShowDialog();
        }
    }
}
