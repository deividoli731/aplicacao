using System;

class Program
{
    static void Main()
    {
        double numero;

        Console.Write("Digite um número: ");
        numero = Convert.ToDouble(Console.ReadLine());

        double dobro = numero * 2;
        double triplo = numero * 3;

        Console.WriteLine("Dobro: " + dobro);
        Console.WriteLine("Triplo: " + triplo);

        if (numero >= 0)
        {
            double raiz = Math.Sqrt(numero);
            Console.WriteLine("Raiz quadrada: " + raiz);
        }
        else
        {
            Console.WriteLine("Não existe raiz quadrada real para número negativo.");
        }
    }
}