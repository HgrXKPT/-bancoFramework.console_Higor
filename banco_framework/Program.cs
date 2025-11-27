using Application;
using Domain.Model;

internal class Program
{
    private static void Main(string[] args)
    {
        float valor;
        Console.Clear();
        Console.WriteLine("Seja bem vindo ao banco Framework");
        Console.WriteLine("Por favor, identifique-se");
        
        var pessoa = Identificacao();

        Console.WriteLine("1 - Deposito");
        Console.WriteLine("2 - Saque");
        Console.WriteLine("3 - Sair");

        ICalculo calculo = new Calculo();
        int opt = int.Parse(Console.ReadLine());
        Console.Clear();

        switch (opt)
        {
            case 1:
                Console.WriteLine("Digite o valor:");
                valor = float.Parse(Console.ReadLine());
                pessoa.Depositar(valor);

                Console.WriteLine($"Saldo atual é {pessoa.Saldo}");
                break;
            case 2:
                Console.WriteLine("Digite o valor:");
                valor = float.Parse(Console.ReadLine());
                pessoa.Sacar(valor);

                Console.WriteLine($"Saldo atual é {pessoa.Saldo}");

                break;
            case 3:
                break;
            default:
                                break;
        }
    }

    

    static Cliente Identificacao()
    {
        var pessoa = new Cliente();

        Console.WriteLine("Seu número de identificação:");
        pessoa.Id = int.Parse(Console.ReadLine());

        Console.WriteLine("Seu nome:");
        pessoa.Nome = Console.ReadLine();

        Console.WriteLine("Seu CPF:");
        pessoa.Cpf = Console.ReadLine();

        Console.WriteLine("Seu saldo:");
        pessoa.Saldo = float.Parse(Console.ReadLine());

        Console.Clear();

        Console.WriteLine($"Como posso ajudar {pessoa.Nome}?");
        Console.ReadKey();
        
        return pessoa;
    }
}