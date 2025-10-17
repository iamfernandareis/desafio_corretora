using System;
namespace CorretoraImobiliaria.Models
{
    public abstract class Imovel
    {
        protected string Endereco;
        protected int Numero;
        protected bool Alugado;

        public Proprietario Dono { get; set; }
        public Inquilino InquilinoAtual { get; set; }

        public Imovel(string endereco, int numero, Proprietario dono)
        {
            this.Endereco = endereco;
            this.Numero = numero;
            this.Alugado = false;
            this.Dono = dono;
            this.InquilinoAtual = null;
        }

        public string GetEndereco() => Endereco;
        public int GetNumero() => Numero;
        public bool EstaAlugado() => Alugado;

        public void AlugarImovel(Inquilino novoInquilino)
        {
            if (!Alugado)
            {
                Alugado = true;
                InquilinoAtual = novoInquilino;
                Console.WriteLine($"Imóvel em {Endereco}, {Numero} foi alugado por {novoInquilino.Nome}.");
            }
            else
            {
                Console.WriteLine($"Imóvel em {Endereco}, {Numero} já estava alugado.");
            }
        }

        public void DisponibilizarImovel()
        {
            if (Alugado)
            {
                Alugado = false;
                InquilinoAtual = null;
                Console.WriteLine($"Imóvel em {Endereco}, {Numero} foi disponibilizado para aluguel.");
            }
            else
            {
                Console.WriteLine($"Imóvel em {Endereco}, {Numero} já estava disponível.");
            }
        }

        public abstract string StatusDisponibilidade();

        public string ContatoProprietario()
        {
            return $"Contato do Proprietário {Dono.Nome}: {Dono.Telefone}";
        }

        public string ContatoInquilino()
        {
            return Alugado && InquilinoAtual != null
                ? $"Contato do Inquilino {InquilinoAtual.Nome}: {InquilinoAtual.Telefone}"
                : "O imóvel não está alugado no momento.";
        }

        public int CalcularAluguel(int valorMensal, int periodoMeses)
        {
            double desconto = 0;

            if (periodoMeses >= 36)
            {
                desconto = 0.10;
            }
            else if (periodoMeses >= 24)
            {
                desconto = 0.05;
            }
            else if (periodoMeses >= 12)
            {
                desconto = 0.02;
            }

            int valorBruto = valorMensal * periodoMeses;
            double valorDesconto = valorBruto * desconto;

            int valorTotal = (int)(valorBruto - valorDesconto);

            if (desconto > 0)
            {
                Console.WriteLine($"Desconto de {desconto * 100}% aplicado para {periodoMeses} meses.");
            }

            return valorTotal;
        }
    }
}