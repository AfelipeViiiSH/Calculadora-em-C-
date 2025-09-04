using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.Clear();

            Console.WriteLine("Seja bem vindo á minha primeira calculadora!");

            Console.WriteLine("1) Soma");
            Console.WriteLine("2) Subtração");
            Console.WriteLine("3) Divisão");
            Console.WriteLine("4) Multiplicação");
            Console.WriteLine("5) Sair");

            Console.WriteLine("-----------");
            Console.WriteLine("Selecione a operação desejada");
            short res = Convert.ToInt16(Console.ReadLine());

            switch (res)
            {
                case 1: Soma(); break;
                case 2: Subtracao(); break;
                case 3: Divisao(); break;
                case 4: Multiplicacao(); break;
                case 5: System.Environment.Exit(0); break;
                default: Menu(); break;
            }
        }

        static void Soma()
        {
            Console.Clear();
            Console.WriteLine("Digite o primeiro valor:");
            float primeiroValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Digite o segundo valor:");
            float segundoValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine(""); //<---- Só pra pular a linha

            float resultado = primeiroValor + segundoValor;
            Console.WriteLine("O resultado da soma é: " + resultado);
            Console.ReadKey();
            Menu();
        }

        static void Subtracao()
        {
            Console.Clear(); // Pra limpar o terminal

            Console.WriteLine("Primeiro valor:");
            float primeiroValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Segundo valor:");
            float segundoValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine(); // Linha em branco.

            float resultado = primeiroValor - segundoValor;

            Console.WriteLine($"O resultado da subtração é: {resultado}");
            Console.ReadKey(); // Para não sair da tela
            Menu();
        }

        static void Divisao()
        {
            Console.Clear();

            Console.WriteLine("Primeiro valor:");
            float primeiroValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Segundo valor:");
            float segundoValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("");

            float resultado = primeiroValor / segundoValor;
            Console.WriteLine($"O resultado da divisâo é: {resultado}");
            Console.ReadKey();
            Menu();

        }

        static void Multiplicacao()
        {
            Console.Clear();

            Console.WriteLine("Pimeiro valor:");
            float primeiroValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("Segundo valor:");
            float segundoValor = Convert.ToInt16(Console.ReadLine());

            Console.WriteLine("");

            float resultado = primeiroValor * segundoValor;

            Console.WriteLine($"O resultado da multiplicação é: {resultado}");
            Console.ReadKey();
            Menu();


        }

    }

}

    
