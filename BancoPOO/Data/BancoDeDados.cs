using BancoPOO.Models;

namespace BancoPOO.Data;

public static class BancoDeDados
{
    public static Cliente[] Clientes = new Cliente[100];
    public static Conta[] Contas = new Conta[100];
    public static Emprestimo[] Emprestimos = new Emprestimo[100];

    public static int TotalClientes = 0;
    public static int TotalContas = 0;
    public static int TotalEmprestimos = 0;
}