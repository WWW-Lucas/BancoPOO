using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoPOO.Models;

//ao criar uma classe, criamos um TIPO DE DADO personalizado

//representa um cliente no banco
//exemplifica o encapsulamento via propriedades
public class Cliente //nome da classe do tipo pública
{
    //Propriedades da classe - descrevem os elementos para a classe existir.
    public int Id { get; set; } 
    public string? Nome { get; set; } //O ? indica que a propriedade pode ser nula
    public string? CPF { get; set; }

    //classe construtora define como a calsse sera instanciada = criada
    public Cliente(int id, string? nome, string cpf) // o construtor recebe tres parametros
    { 
        Id = id; //significa que o ID da classe recebe o valor do parametro ID
        Nome = nome;
        CPF = cpf;
    }

    //sobrescrita do metodo ToString() para exibir as informações do cliente
    public override string ToString()
    {
        return $"Id: {Id}, Nome: {Nome}, CPF: {CPF} ";
    }



}
