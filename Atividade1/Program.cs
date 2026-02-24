using System;
namespace Atividade1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("======= CLASSIFICADOR DE TRIÂNGULOS =======");

                Console.Write("Informe o valor do X: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Informe o valor do Y: ");
                int y = int.Parse(Console.ReadLine());
                Console.Write("Informe o valor do Z: ");
                int z = int.Parse(Console.ReadLine());

                Console.WriteLine();

                if (x + y > z && x + z > y && y + z > x)
                {
                    Console.WriteLine("Triângulo Válido!");

                    if (x == y && y == z)
                    {
                        Console.WriteLine("É um Equilátero");
                    }
                    else if (x == y || y == z || x == z)
                    {
                        Console.WriteLine("É um Isósceles");
                    }
                    else
                    {
                        Console.WriteLine("É um Escaleno");
                    }
                }
                else
                {
                    Console.WriteLine("Triângulo Inválido!");
                }

                Console.WriteLine("\n1 - Verificar novo triângulo");
                Console.WriteLine("2 - Sair");
                Console.Write("Digite (1 ou 2): ");
                int opcao = int.Parse(Console.ReadLine());

                if (opcao == 2)
                    break;

                Console.Clear();
            }

        }
    }
}

// Anthoni da Luz.
