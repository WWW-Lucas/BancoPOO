using BancoPOO.Data;
using BancoPOO.Models;

public static class EmprestimoService
{
    public static Emprestimo Solicitar(Conta conta, decimal valor)
    {
        int id = BancoDeDados.TotalEmprestimos + 1;
        var emp = new Emprestimo(id, conta, valor);
        /*
        // regra simples para aula: poupança só até 2 mil
        if (valor <= 2000 || conta is ContaCorrente)
        {
            emp.Aprovar();
        }*/

        BancoDeDados.Emprestimos[BancoDeDados.TotalEmprestimos++] = emp;
        return emp;
    }
}