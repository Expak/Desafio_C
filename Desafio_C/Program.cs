using Repository;
using Services;
using System;
using System.Drawing;

class Program
{
    private PacoteRepository pacoteRepository;
    private PacoteService calculoFrete;
    private int id = 0;

    static void Main()
    {
        Program program = new Program();
        program.Executar();
    }
    public Program()
    {
        pacoteRepository = new PacoteRepository();
        calculoFrete = new PacoteService(pacoteRepository);
    }
    public void Executar()
    {
        bool executando = true;

        while (executando)
        {
            Console.Clear();

            Console.WriteLine("==================================");
            Console.WriteLine("Digite qual operação deseja fazer");
            Console.WriteLine("1: Cadastrar um Pacote");
            Console.WriteLine("2: Modificar o Status de um Pacote");
            Console.WriteLine("3: Verificar o relatório dos pacotes");
            Console.WriteLine("0: Sair");
            Console.WriteLine("==================================");

            ConsoleKeyInfo tecla = Console.ReadKey(true);

            switch (tecla.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    cadastrarPacote();
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Console.WriteLine("\n\n>>> Modificar Status");
                    modificarCadastro();
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Console.WriteLine("\n\n>>> Relatório de Pacotes");
                    relatorioPacotes();
                    break;

                case ConsoleKey.D0:
                case ConsoleKey.NumPad0:
                    executando = false;
                    break;

                default:
                    Console.WriteLine("\n\nOpção inválida!");
                    Pausar();
                    break;
            }
        }

        Console.WriteLine("\nPrograma encerrado.");
    }

    static void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(true);
    }
    public void cadastrarPacote()
    {
        Console.Clear();

        Console.WriteLine(">>> Cadastro de Pacote");
        Console.WriteLine("==================================");
        Console.WriteLine(">>> Digite o tipo de serviço.");
        Console.WriteLine("1: Standard.");
        Console.WriteLine("2: Express.");
        Console.WriteLine("==================================");

        // chamar método de cadastro aqui
        ConsoleKeyInfo tecla = Console.ReadKey(true);

        var tipoServico = tecla.Key;

        decimal peso = 0;
        bool valorValido = false;

        id = pacoteRepository.QuantidadePacotes() + 1;

        while (!valorValido)
        {
            Console.Write("\nDigite o peso do pacote: ");

            string entrada = Console.ReadLine();

            valorValido = decimal.TryParse(entrada, out peso);

            if (!valorValido)
            {
                Console.WriteLine("Valor inválido! Digite um número decimal válido.");
            }
        }
        switch (tecla.Key)
        {
            case ConsoleKey.D1:
            case ConsoleKey.NumPad1:
                calculoFrete.CadastraPacote(id, 1, peso);

                Console.WriteLine($"Cadastro realizado para o serviço Standard com o peso informado: {peso} com id: {id}");
                Pausar();

                break;

            case ConsoleKey.D2:
            case ConsoleKey.NumPad2:
                calculoFrete.CadastraPacote(id, 2, peso);

                Console.WriteLine($"Cadastro realizado para o serviço Express com o peso informado: {peso} com id: {id}");
                Pausar();

                break;
        }
    }

    public void modificarCadastro()
    {
        Console.Clear();

        Console.WriteLine(">>> Modificar Status do Pacote");
        int idPacote = 0;
        int statusPacote = 0;
        string nomeStatus = "";
        bool valorValido = false;

        while (!valorValido)
        {
            Console.WriteLine("==================================");
            Console.WriteLine(">>> Digite o qual pacote.");
            Console.WriteLine("==================================");

            string entrada = Console.ReadLine();

            valorValido = int.TryParse(entrada, out idPacote);

            if (!valorValido)
            {
                Console.WriteLine("Valor inválido! Digite um número decimal válido.");
            }
        }

        valorValido = false;

        while (!valorValido)
        {
            Console.WriteLine("==================================");
            Console.WriteLine(">>> Digite o status para o pacote.");
            Console.WriteLine("1: Pedente.");
            Console.WriteLine("2: Em trânsito.");
            Console.WriteLine("3: Entregue.");
            Console.WriteLine("==================================");

            string entrada = Console.ReadLine();

            valorValido = int.TryParse(entrada, out statusPacote);

            if (!valorValido)
            {
                Console.WriteLine("Valor inválido! Digite um número valido válido.");
            }

            if (!new[] { 1, 2, 3 }.Contains(statusPacote))
            {
                Console.WriteLine("Valor inválido! Digite um número valido válido.");
            }
        }

        calculoFrete.GerenciaStatus(idPacote, statusPacote);

        if (statusPacote == 1)
            nomeStatus = "pedente";
        if (statusPacote == 2)
            nomeStatus = "em trânsito";
        if (statusPacote == 3)
            nomeStatus = "entregue";

        Console.WriteLine($"Modifica o status do pacote: {idPacote} para {nomeStatus}");
        Pausar();
    }

    public void relatorioPacotes()
    {
        Console.Clear();

        Console.WriteLine(">>> Relatório de Pacotes");

        var relatorioTotal = calculoFrete.GerarRelatorio();

        Console.WriteLine(relatorioTotal);
        Pausar();

    }
}