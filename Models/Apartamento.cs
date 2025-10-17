namespace CorretoraImobiliaria.Models;

public class Apartamento : Imovel

{
    public Apartamento(string endereco, int numero, Proprietario dono)
        : base(endereco, numero, dono)
    {

    }

    public override string StatusDisponibilidade()
    {
        return Alugado
            ? $"O apartamento de número ({Numero}) está alugado."
            : $"O apartamento de número ({Numero}) está disponível.";
    }
}