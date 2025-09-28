using System;
using System.Net.Sockets;


namespace parte1
{
    class Parte1
    {
        static void Main()
        {
            int A, B;
            int soma, subtracao, multiplicacao, divisao;

            Console.Write("Digite o valor do primeiro número: ");
            A = int.Parse(Console.ReadLine());

            Console.Write("Digite o valor do segundo número: ");
            B = int.Parse(Console.ReadLine());

            soma = A + B;
            subtracao = A - B;
            multiplicacao = A * B;
            divisao = A / B;

            Console.WriteLine($"Os valores digitados foram: A-{A} e B-{B}");

            Console.WriteLine("Escolha a operação");
            Console.WriteLine("1 - para somar");
            Console.WriteLine("2 - para subtrair");
            Console.WriteLine("3 - para multiplicar");
            Console.WriteLine("4 - para dividir");

            int opcao = int.Parse(Console.ReadLine());
            Console.ReadLine();

            switch (opcao)
            {
                case 1: Console.WriteLine($"{soma}\n");
                    break;

                case 2: Console.WriteLine($"{subtracao}");
                    break;

                case 3: Console.WriteLine($"{multiplicacao}");
                    break;

                case 4:
                    if (B != 0)
                    {
                        Console.WriteLine($"{divisao}");
                    }
                    else
                        Console.WriteLine("Erro: Não existe divisão por zero");
                    break;

                default: 
                    Console.WriteLine("opção inválida");
                    break;

            }
        }
    }
}