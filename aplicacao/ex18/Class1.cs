using System;

class Program
{
    static void Main()
    {
        int idade;
        int soma = 0;

        for (int i = 1; i <= 5; i++)
        {
            Console.Write("Digite a idade " + i + ": ");
            idade = Convert.ToInt32(Console.ReadLine());

            soma += idade;
        }

        double media = (double)soma / 5;

        Console.WriteLine("A média das idades é: " + media);
    }
}