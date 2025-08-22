using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desafiosCSharp.Models
{
    public class Desafio2
    {
        public void Exercicio()
        {
            Console.Write("Digite seu peso em quilogramas (kg): ");
            double peso = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite sua altura em metros (m): ");
            double altura = Convert.ToDouble(Console.ReadLine());

            double imc = peso / (altura * altura);

            string classificacao;
            if (imc < 18.5)
                classificacao = "Abaixo do peso.";
            else if (imc < 25)
                classificacao = "Peso normal.";
            else if (imc < 30)
                classificacao = "Sobrepeso.";
            else if (imc < 35)
                classificacao = "Obesidade Grau I.";
            else if (imc < 40)
                classificacao = "Obesidade Grau II.";
            else
                classificacao = "Obesidade Grau III.";

            Console.WriteLine($"\nSeu IMC é: {imc:F2}");
            Console.WriteLine($"Sua classificação é: {classificacao}");
        }
    }
}
