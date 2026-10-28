namespace ProjetoGerenciamentoVeiculos.Utils
{
    public static class TratadorErros
    {
        public static void Mostrar(Exception erro)
        {
            // Registrar todos os erros
            Logger.Registrar(erro);

            string mensagem;

            // Erros conhecidos, com mensagens amigáveis
            if (erro is ArgumentException ||
                erro is InvalidOperationException)
            {
                mensagem = erro.Message;
            }
            else
            {
                // Evita mostrar detalhes técnicos ao usuário
                mensagem =
                    "Ocorreu um erro inesperado.\n" +
                    "Consulte o log para mais informações.";
            }

            MessageBox.Show(
                mensagem,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
