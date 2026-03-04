using System;

class Program
{
    static void Main()
    {
        int numero;
        long fatorial = 1;

        Console.Write("Digite um número: ");
        numero = Convert.ToInt32(Console.ReadLine());

        if (numero < 0)
        {
            Console.WriteLine("Fatorial não existe para números negativos.");
        }
        else
        {
            for (int i = 1; i <= numero; i++)
            {
                fatorial *= i;
            }

            Console.WriteLine("Fatorial de " + numero + " é: " + fatorial);
        }
    }
}