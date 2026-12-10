using System;
using Banco;

try
{
var user1 = new Tesouro("Carlos", 0);
Console.WriteLine($"\n{user1.Nome}, Valor inicial: {user1.Valor}");
user1.Deposito(5000);
Console.WriteLine($"{user1.Nome}, Valor após depósito: {user1.Valor}");
user1.Saque(2300);
Console.WriteLine($"{user1.Nome}, Valor após saque: {user1.Valor}");
}
catch (Exception ex1)
{
    Console.WriteLine("Erro: " + ex1.Message);
}




var user2 = new Poupanca("Maria", 2000);
try
{
Console.WriteLine($"\n{user2.Nome}, Valor inicial: {user2.Valor}");
user2.Deposito(5000);
Console.WriteLine($"{user2.Nome}, Valor após depósito: {user2.Valor}");
user2.Saque(2300);
Console.WriteLine($"{user2.Nome}, Valor após saque: {user2.Valor}");
}
catch (Exception ex2)
{
    Console.WriteLine("Erro: " + ex2.Message);
}





var user3 = new Conta("João", 3000);

try
{
    Console.WriteLine($"\n{user3.Nome}, Valor inicial: {user3.Valor}");
    user3.Saque(2000);
    Console.WriteLine($"{user3.Nome}, Valor após saque: {user3.Valor}");
}
catch (Exception ex3)
{
    Console.WriteLine("Erro: " + ex3.Message);
}

