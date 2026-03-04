using System;

class Program
{
    static void Main()
    {
        int contador = 1;
        int soma = 0;
        int numero;

        do
        {
            Console.Write("Digite o número " + contador + ": ");
            numero = Convert.ToInt32(Console.ReadLine());

            soma += numero;
            contador++;

        } while (contador <= 5);

        Console.WriteLine("A soma dos 5 números é: " + soma);
    }
}