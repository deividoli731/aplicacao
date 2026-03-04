using System;

class Program
{
    static void Main()
    {
        int A, B, C;

        Console.Write("Digite o primeiro número: ");
        A = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        B = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o terceiro número: ");
        C = Convert.ToInt32(Console.ReadLine());

        if (A > 0 && B > 0 && C > 0)
        {
            int soma = A + B + C;
            Console.WriteLine("A soma é: " + soma);
        }
        else
        {
            Console.WriteLine("Erro: todos os números devem ser positivos.");
        }
    }
}