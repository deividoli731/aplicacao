using System;

class Program
{
    static void Main()
    {
        int numero;

        Console.Write("Digite um número: ");
        numero = Convert.ToInt32(Console.ReadLine());

        if (numero > 0)
        {
            Console.WriteLine("O número é POSITIVO.");
        }
        else if (numero < 0)
        {
            Console.WriteLine("O número é NEGATIVO.");
        }
        else
        {
            Console.WriteLine("O número é ZERO.");
        }
    }
}