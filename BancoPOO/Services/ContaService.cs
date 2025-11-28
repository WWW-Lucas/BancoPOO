using BancoPOO.Data;
using BancoPOO.Models;

namespace BancoPOO.Services
{
    public static class ContaService
    {
        public static Conta CriarConta(int tipo, Cliente cliente)
        {
            int numero = BancoDeDados.TotalContas + 1;
            Conta conta = tipo == 1
                ? new ContaCorrente(numero, cliente)
                : new ContaPoupanca(numero, cliente);

            BancoDeDados.Contas[BancoDeDados.TotalContas++] = conta;
            return conta;
        }

        public static Conta BuscarConta(int numero)
        {
            for (int i = 0; i < BancoDeDados.TotalContas; i++)
            {
                if (BancoDeDados.Contas[i].Numero == numero)
                    return BancoDeDados.Contas[i];
            }
            return null;
        }
    }
}