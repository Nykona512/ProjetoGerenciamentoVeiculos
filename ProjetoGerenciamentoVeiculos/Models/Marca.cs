namespace ProjetoGerenciamentoVeiculos.Models
{
    public class Marca
    {
        public int Codigo { get; set; }

        public string Nome { get; set; } = "";

        public override string ToString()
        {
            return Nome;
        }
    }
}
