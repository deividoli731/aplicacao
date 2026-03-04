using System;

class Program
{
    static void Main()
    {
        int numero;

        Console.Write("Digite um número: ");
        numero = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Divisores de " + numero + ":");

        for (int i = 1; i <= numero; i++)
        {
            if (numero % i == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}