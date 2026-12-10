using System;
using Banco;

public class Poupanca : Conta
{
    public Poupanca(string nome, int valor) : base(nome, valor)
    {
    }
 public override int Deposito(int quantia)
    {
        base.Deposito(quantia + 5);
        return Valor;
    }
}