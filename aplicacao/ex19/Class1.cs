using System;

class Program
{
    static void Main()
    {
        int numero;
        bool primo = true;

        Console.Write("Digite um número: ");
        numero = Convert.ToInt32(Console.ReadLine());

        if (numero <= 1)
        {
            primo = false;
        }
        else
        {
            for (int i = 2; i < numero; i++)
            {
                if (numero % i == 0)
                {
                    primo = false;
                    break;
                }
            }
        }

        if (primo)
        {
            Console.WriteLine("O número é PRIMO.");
        }
        else
        {
            Console.WriteLine("O número NÃO é primo.");
        }
    }
}