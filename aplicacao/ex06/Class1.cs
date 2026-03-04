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

        if (A > B && A > C)
        {
            Console.WriteLine("O maior número é: " + A);
        }
        else if (B > A && B > C)
        {
            Console.WriteLine("O maior número é: " + B);
        }
        else
        {
            Console.WriteLine("O maior número é: " + C);
        }
    }
}