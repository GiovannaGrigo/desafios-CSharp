using desafiosCSharp.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Escolha o desafio 1, 2 ou 3: ");
        string opcao = Console.ReadLine();

        if (opcao == "1")
        {
            Desafio1 desafio1 = new();
            desafio1.Exercicio();
        }
        else if (opcao == "2")
        {
            Desafio2 desafio2 = new();
            desafio2.Exercicio();
        }
        else if (opcao == "3")
        {
            Desafio3 desafio3 = new();
            desafio3.Exercicio();
        }
        else
        {
            Console.WriteLine("Opção inválida!");
        }
    }
}