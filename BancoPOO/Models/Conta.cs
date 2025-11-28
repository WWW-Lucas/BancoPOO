using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoPOO.Models;

//abstract = não pode ser instanciada diretamente
public abstract class Conta
{
    public int Numero { get; set; } //numero da conta
    public Cliente Cliente { get; set; } //Cliente dono da conta
    public decimal Saldo { get; protected set; } //Saldo da conta, protegido para ser alterado apenas dentro da classe

    //construtor da classe Conta

    public Conta(int numero, Cliente cliente)
    {
        Numero = numero;
        Cliente = cliente;
        Saldo = 0; //Saldo inicial zero
    }

    public void Depositar(decimal valor)
    {
        Saldo = Saldo + valor; //Saldo =+ valor;
    }
    public void Sacar(decimal valor)
    {
        if (valor > Saldo)
        {
            Console.WriteLine("Saldo insuficiente");
        }
        else
        {
            Saldo = Saldo - valor;
        }
    }
}

