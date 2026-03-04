using System;

class Program
{
    static void Main()
    {
        double num1, num2;
        string operacao;

        Console.Write("Digite o primeiro número: ");
        num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a operação (+, -, *, /): ");
        operacao = Console.ReadLine();

        if (operacao == "+")
        {
            Console.WriteLine("Resultado: " + (num1 + num2));
        }
        else if (operacao == "-")
        {
            Console.WriteLine("Resultado: " + (num1 - num2));
        }
        else if (operacao == "*")
        {
            Console.WriteLine("Resultado: " + (num1 * num2));
        }
        else if (operacao == "/")
        {
            if (num2 != 0)
            {
                Console.WriteLine("Resultado: " + (num1 / num2));
            }
            else
            {
                Console.WriteLine("Erro: divisão por zero.");
            }
        }
        else
        {
            Console.WriteLine("Operação inválida.");
        }
    }
}