using CorretoraImobiliaria.Models;

namespace CorretoraImobiliaria
{
    class Program
    {
        static List<Imovel> listaDeImoveis = new List<Imovel>();

        static void Main(string[] args)
        {
            MenuPrincipal();
        }

        static void MenuPrincipal()
        {

            bool executando = true;
            while (executando)
            {
                Console.Clear();
                Console.WriteLine("=== Corretora GFT - Menu Principal ===");
                Console.WriteLine("1. Cadastrar Novo Imóvel (Casa/Apartamento)");
                Console.WriteLine("2. Listar Todos os Imóveis");
                Console.WriteLine("3. Alugar/Disponibilizar Imóvel");
                Console.WriteLine("4. Listar Imóveis Alugados (Melhoria)");
                Console.WriteLine("5. Calcular Aluguel (Período)");
                Console.WriteLine("6. Deletar Imóvel");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");

                string escolha = Console.ReadLine()!;

                switch (escolha)
                {
                    case "1":
                        CadastrarNovoImovel();
                        break;
                    case "2":
                        ListarTodosImoveis();
                        break;
                    case "3":
                        AlugarOuDisponibilizarImovel();
                        break;
                    case "4":
                        ListarImoveisAlugados();
                        break;
                    case "5":
                        CalcularAluguel();
                        break;
                    case "6":
                        DeletarImovel();
                        break;
                    case "0":
                        executando = false;
                        Console.WriteLine("Sistema encerrado.");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Pressione qualquer tecla para continuar.");
                        break;
                }

                if (escolha != "0")
                {
                    Console.WriteLine("Pressione uma tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void ListarTodosImoveis()
        {
            Console.Clear();
            Console.WriteLine("--- TODOS OS IMÓVEIS CADASTRADOS ---");

            if (listaDeImoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            int idx = 1;
            foreach (var imovel in listaDeImoveis)
            {
                Console.WriteLine($"[{idx}] Tipo: {imovel.GetType().Name}");
                Console.WriteLine($"Endereço: {imovel.GetEndereco()}, {imovel.GetNumero()}");
                Console.WriteLine($"Status: {imovel.StatusDisponibilidade()}");
                Console.WriteLine($"Proprietário: {imovel.Dono.Nome}");

                if (imovel.EstaAlugado() && imovel.InquilinoAtual != null)
                {
                    Console.WriteLine($"Inquilino: {imovel.InquilinoAtual.Nome}");
                }
                Console.WriteLine("--------------------------------------");
                idx++;
            }
        }

        static void ListarImoveisAlugados()
        {
            Console.Clear();
            Console.WriteLine("--- Lista de Imóveis Alugados ---");

            var alugados = listaDeImoveis.FindAll(i => i.EstaAlugado());

            if (alugados.Count == 0)
            {
                Console.WriteLine("Não há imóveis alugados no momento.");
                return;
            }

            int idx = 1;
            foreach (var imovel in alugados)
            {
                Console.WriteLine($"[{idx}] Tipo: {imovel.GetType().Name}");
                Console.WriteLine($"Endereço: {imovel.GetEndereco()}, {imovel.GetNumero()}");
                Console.WriteLine($"Proprietário: {imovel.Dono.Nome} - {imovel.ContatoProprietario()}");
                if (imovel.InquilinoAtual != null)
                {
                    Console.WriteLine($"Inquilino: {imovel.InquilinoAtual.Nome} - {imovel.ContatoInquilino()}");
                }
                Console.WriteLine("--------------------------------------");
                idx++;
            }
        }

        static void CadastrarNovoImovel()
        {
            Console.Clear();
            Console.WriteLine("--- Cadastrar Novo Imóvel ---");
            Console.Write("Tipo (C)asa / (A)partamento: ");
            string tipo = Console.ReadLine()!.Trim().ToUpper();

            Console.Write("Endereço: ");
            string endereco = Console.ReadLine()!;

            int numero;
            while (true)
            {
                Console.Write("Número: ");
                if (int.TryParse(Console.ReadLine(), out numero)) break;
                Console.WriteLine("Número inválido. Tente novamente.");
            }

            Console.WriteLine("--- Dados do Proprietário ---");
            Console.Write("Nome: ");
            string nomeProp = Console.ReadLine()!;
            Console.Write("Telefone: ");
            string telProp = Console.ReadLine()!;
            Console.Write("CPF: ");
            string cpfProp = Console.ReadLine()!;

            var proprietario = new Proprietario(nomeProp, telProp, cpfProp);

            Imovel novoImovel;
            if (tipo == "C")
            {
                novoImovel = new Casa(endereco, numero, proprietario);
            }
            else
            {
                novoImovel = new Apartamento(endereco, numero, proprietario);
            }

            listaDeImoveis.Add(novoImovel);
            Console.WriteLine("Imóvel cadastrado com sucesso.");
        }

        static void AlugarOuDisponibilizarImovel()
        {
            Console.Clear();
            Console.WriteLine("--- Alugar / Disponibilizar Imóvel ---");

            if (listaDeImoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            for (int i = 0; i < listaDeImoveis.Count; i++)
            {
                var im = listaDeImoveis[i];
                Console.WriteLine($"[{i + 1}] {im.GetType().Name} - {im.GetEndereco()}, {im.GetNumero()} - {(im.EstaAlugado() ? "Alugado" : "Disponível")}");
            }

            int escolha;
            while (true)
            {
                Console.Write("Escolha o número do imóvel: ");
                if (int.TryParse(Console.ReadLine(), out escolha) && escolha >= 1 && escolha <= listaDeImoveis.Count) break;
                Console.WriteLine("Escolha inválida. Tente novamente.");
            }

            var selecionado = listaDeImoveis[escolha - 1];

            if (selecionado.EstaAlugado())
            {
                Console.Write("Deseja disponibilizar este imóvel? (S/N): ");
                var resp = Console.ReadLine()!.Trim().ToUpper();
                if (resp == "S")
                {
                    selecionado.DisponibilizarImovel();
                }
                else
                {
                    Console.WriteLine("Operação cancelada.");
                }
            }
            else
            {
                Console.WriteLine("--- Dados do Inquilino ---");
                Console.Write("Nome: ");
                string nomeInq = Console.ReadLine()!;
                Console.Write("Telefone: ");
                string telInq = Console.ReadLine()!;
                Console.Write("CPF: ");
                string cpfInq = Console.ReadLine()!;

                var inquilino = new Inquilino(nomeInq, telInq, cpfInq);
                selecionado.AlugarImovel(inquilino);
            }
        }

        static void CalcularAluguel()
        {
            Console.Clear();
            Console.WriteLine("--- Calcular Aluguel (Período) ---");

            if (listaDeImoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            for (int i = 0; i < listaDeImoveis.Count; i++)
            {
                var im = listaDeImoveis[i];
                Console.WriteLine($"[{i + 1}] {im.GetType().Name} - {im.GetEndereco()}, {im.GetNumero()}");
            }

            int escolha;
            while (true)
            {
                Console.Write("Escolha o número do imóvel: ");
                if (int.TryParse(Console.ReadLine(), out escolha) && escolha >= 1 && escolha <= listaDeImoveis.Count) break;
                Console.WriteLine("Escolha inválida. Tente novamente.");
            }

            int valorMensal;
            while (true)
            {
                Console.Write("Valor mensal (inteiro): ");
                if (int.TryParse(Console.ReadLine(), out valorMensal) && valorMensal >= 0) break;
                Console.WriteLine("Valor inválido. Tente novamente.");
            }

            int meses;
            while (true)
            {
                Console.Write("Período (meses): ");
                if (int.TryParse(Console.ReadLine(), out meses) && meses > 0) break;
                Console.WriteLine("Período inválido. Tente novamente.");
            }

            var selecionado = listaDeImoveis[escolha - 1];
            int total = selecionado.CalcularAluguel(valorMensal, meses);
            Console.WriteLine($"Valor total para {meses} meses: {total}");
        }

        static void DeletarImovel()
        {
            Console.Clear();
            Console.WriteLine("--- Deletar Imóvel ---");

            if (listaDeImoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                return;
            }

            for (int i = 0; i < listaDeImoveis.Count; i++)
            {
                var im = listaDeImoveis[i];
                Console.WriteLine($"[{i + 1}] {im.GetType().Name} - {im.GetEndereco()}, {im.GetNumero()}");
            }

            int escolha;
            while (true)
            {
                Console.Write("Escolha o número do imóvel a deletar: ");
                if (int.TryParse(Console.ReadLine(), out escolha) && escolha >= 1 && escolha <= listaDeImoveis.Count) break;
                Console.WriteLine("Escolha inválida. Tente novamente.");
            }

            listaDeImoveis.RemoveAt(escolha - 1);
            Console.WriteLine("Imóvel removido com sucesso.");
        }

    }
}