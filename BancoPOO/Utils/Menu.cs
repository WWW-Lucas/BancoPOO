using System;
using BancoPOO.Data;
using BancoPOO.Models;

namespace BancoPOO.Utils;

public static class Menu
{
    public static void Exibir()
    {

        while (true)
        {
            Console.WriteLine("\n===== MENU BANCO =====");
            Console.WriteLine("1 - Cadastrar Cliente");
            Console.WriteLine("2 - Criar Conta");
            Console.WriteLine("3 - Depositar");
            Console.WriteLine("4 - Sacar");
            Console.WriteLine("5 - Solicitar Empréstimo");
            Console.WriteLine("6 - Listar Contas");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");
        
            int opc = int.Parse(Console.ReadLine());
            Console.Clear();
            switch(opc)
            {
                case 1: CadastrarCliente(); break;
                case 2: CriarConta(); break;
                //case 3: Depositar(); break;
                //case 4: Sacar(); break;
              //  case 5: Emprestimo(); break;
                case 6: ListarContas(); break;
                case 0: return;

            }

        }

    }

    private static void CadastrarCliente()
    {
        Console.Write("Nome do cliente");
        string nome = Console.ReadLine();

        Console.Write("CPF do cliente");
        string cpf = Console.ReadLine();

        int id = BancoDeDados.TotalClientes + 1;
        var cliente = new Cliente(id, nome, cpf);
        BancoDeDados.Clientes[BancoDeDados.TotalClientes++] = cliente;
        Console.WriteLine("Cliente cadastrado com sucesso");
    }

    static void ListarContas()
    {
        Console.WriteLine("==== LISTA DE CONTAS ====");
        for (int i = 0; i < BancoDeDados.TotalContas; i++)
        {
            var conta = BancoDeDados.Contas[i];

            if (conta == null)
            {
                Console.WriteLine("Nenhuma conta cadastrada.");
                continue;
            }
            if (conta.Cliente == null)
            {
                Console.WriteLine("Conta com cliente inválido.");
                continue;
            }
            Console.WriteLine($"Conta #{conta.Numero} | Cliente: {conta.Cliente.Nome} | Saldo: {conta.Saldo:C}");
        }
    }

    public static void CriarConta()
    {
        Console.Clear();
        Console.WriteLine("==== CRIAR CONTA ====");

        //ler nome cliente
        Console.Write("Nome do Cliente: ");
        string nome = Console.ReadLine();
        //ler cpf cliente
        Console.Write("CPF do Cliente: ");
        string cpf = Console.ReadLine();

        //2 gerar o ID
        int id = BancoDeDados.TotalClientes + 1;

        //3 criar o cliente
        var cliente = new Cliente(id, nome, cpf);

        //4 armazenar o cliente no banco de dados,
        BancoDeDados.Clientes[BancoDeDados.TotalClientes++] = cliente;
        //BancoDeDados.TotalClientes++;

        //5 criar a conta
        Console.WriteLine("\nTipo da Conta:");
        Console.WriteLine("1 - Conta Corrente");
        Console.WriteLine("2 - Conta Poupança");
        Console.Write("Escolha: ");
        int tipoConta = int.Parse(Console.ReadLine());

        int numeroConta = new Random().Next(1000, 9999);

        Conta novaConta;
        if (tipoConta == 1)
        {
            novaConta = new ContaCorrente(numeroConta, cliente);
        }
        else
        {
            novaConta = new ContaPoupanca(numeroConta, cliente);
        }

        //salvar no array de contas
        BancoDeDados.Contas[BancoDeDados.TotalContas++] = novaConta;
        BancoDeDados.TotalContas++;

        // 7. FEEDBACK FINAL
        Console.WriteLine("\nCadastro concluído!");
        Console.WriteLine($"Cliente: {cliente.Nome}");
        Console.WriteLine($"Conta Nº: {novaConta.Numero}");
        Console.WriteLine("Tipo da Conta: " + (tipoConta == 1 ? "Corrente" : "Poupança"));

        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();



    }

}
