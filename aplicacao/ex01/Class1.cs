using System;

class Program
{
    static void Main()
    {
        int num1, num2;

        Console.Write("Digite o primeiro número: ");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        num2 = Convert.ToInt32(Console.ReadLine());

        int soma = num1 + num2;
        int subtracao = num1 - num2;
        int multiplicacao = num1 * num2;

        Console.WriteLine("Soma: " + soma);
        Console.WriteLine("Subtração: " + subtracao);
        Console.WriteLine("Multiplicação: " + multiplicacao);

        if (num2 != 0)
        {
            double divisao = (double)num1 / num2;
            Console.WriteLine("Divisão: " + divisao);
        }
        else
        {
            Console.WriteLine("Não é possível dividir por zero.");
        }
    }
}