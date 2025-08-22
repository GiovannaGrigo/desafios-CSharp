using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desafiosCSharp.Models
{
    public class Desafio1
    {
        public void Exercicio()
        {
            int soma = 0;

            for (int i = 1; i <= 10; i++)
            {
                soma += i;
            }
            Console.WriteLine($"A soma dos números de 1 a 10 é: {soma}");
        }
    }
}
