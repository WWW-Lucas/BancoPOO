namespace BancoPOO.Models
{
    public class ContaCorrente : Conta
    {
        public ContaCorrente(int numero, Cliente cliente)
            : base(numero, cliente)
        {
        }
        
    }
}