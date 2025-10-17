namespace CorretoraImobiliaria.Models;

public class Casa : Imovel
{
    public Casa(string endereco, int numero, Proprietario dono)
        : base(endereco, numero, dono)


    {

    }

    public override string StatusDisponibilidade()
    {

        return Alugado
            ? "A casa está alugada."
            : "A casa está disponível.";
    }
}