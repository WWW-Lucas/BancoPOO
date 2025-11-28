using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace BancoPOO.Models;

public class ContaPoupanca : Conta
{   
    //informo que o construtor da classe ContaCorrente
    //Com herança da classe conta. todos os parametros da classe Conta
    //podem ser usado aqui.
    public ContaPoupanca(int numero, Cliente cliente)
        : base(numero, cliente)
    {

    }
   
    

}
