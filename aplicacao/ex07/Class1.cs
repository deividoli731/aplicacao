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

        if (num1 > num2)
        {
            Console.WriteLine("O maior número é: " + num1);
        }
        else if (num2 > num1)
        {
            Console.WriteLine("O maior número é: " + num2);
        }
        else
        {
            Console.WriteLine("Números iguais.");
        }
    }
}