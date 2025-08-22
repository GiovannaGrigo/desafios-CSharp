using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desafiosCSharp.Models
{
    public class Desafio3
    {
        public void Exercicio()
        {
            Console.WriteLine("Calculadora Simples");
            Console.WriteLine("====================");

            Console.Write("Digite o primeiro número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a operação (+, -, *, /): ");
            char operacao = Convert.ToChar(Console.ReadLine());

            double resultado = 0;
            bool operacaoValida = true;

            switch (operacao)
            {
                case '+':
                    resultado = num1 + num2;
                    break;
                case '-':
                    resultado = num1 - num2;
                    break;
                case '*':
                    resultado = num1 * num2;
                    break;
                case '/':
                    if (num2 != 0)
                    {
                        resultado = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Erro: Divisão por zero não é permitida!");
                        operacaoValida = false;
                    }
                    break;
                default:
                    Console.WriteLine("Operação inválida!");
                    operacaoValida = false;
                    break;
            }

            if (operacaoValida)
            {
                Console.WriteLine($"Resultado: {num1} {operacao} {num2} = {resultado}");
            }

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
