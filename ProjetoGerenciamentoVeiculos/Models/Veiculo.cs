namespace ProjetoGerenciamentoVeiculos.Models;

public abstract class Veiculo
{
    public int Codigo { get; set; }
    public string Placa { get; set; } = "";
    public string Modelo { get; set; } = "";
    public int Ano { get; set; }
    public Marca Marca { get; set; } = new();
    public abstract string Tipo { get; }

    public static Veiculo Criar(string tipo) => tipo switch
    {
        "CARRO" => new Carro(),
        "MOTO" => new Moto(),
        _ => throw new ArgumentException("Selecione carro ou moto.")
    };
}
