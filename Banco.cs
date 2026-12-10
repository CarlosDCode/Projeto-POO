namespace Banco;

public class Conta

{
    public string Nome { get; set; }
    public int Valor { get; private set; }

public Conta(string nome, int valor)
    {
        Nome  = nome;
        Valor = valor;
    }

public virtual int Deposito(int quantia)
{
    Valor += quantia;
    return Valor;
}

public int Saque(int quantia)
{
    if (quantia <= Valor)
    {
        Valor -= quantia;
        return Valor;
    }
    else
    {
        throw new Exception("Saldo insuficiente pobre.");
    }
}
}