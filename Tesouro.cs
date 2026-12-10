using System;
using Banco;

public class Tesouro : Conta
{
    public Tesouro(string nome, int valor) : base (nome, valor)
    {
        
    }
public override int Deposito(int quantia)
    {
        base.Deposito(quantia + 15);
        return Valor;
    }
}