using System;

class Program
{
    static void Main()
    {
        int A, B, C;

        Console.Write("Digite o valor de A: ");
        A = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o valor de B: ");
        B = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o valor de C: ");
        C = Convert.ToInt32(Console.ReadLine());

        int R = (A + B) * (A + B);
        int S = (B + C) * (B + C);

        int D = R + S;

        Console.WriteLine("Valor de R: " + R);
        Console.WriteLine("Valor de S: " + S);
        Console.WriteLine("Valor de D (R + S): " + D);
    }
}