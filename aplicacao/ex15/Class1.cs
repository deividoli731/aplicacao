using System;

class Program
{
    static void Main()
    {
        int numero;
        int contadorPares = 0;
        int contadorImpares = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Digite o número " + i + ": ");
            numero = Convert.ToInt32(Console.ReadLine());

            if (numero % 2 == 0)
            {
                contadorPares++;
            }
            else
            {
                contadorImpares++;
            }
        }

        Console.WriteLine("Quantidade de números pares: " + contadorPares);
        Console.WriteLine("Quantidade de números ímpares: " + contadorImpares);
    }
}