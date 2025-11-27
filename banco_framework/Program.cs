using Domain.Model;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Seja bem vindo ao banco Framework");
        Console.WriteLine("Por favor, identifique-se");
        
        var pessoa = Identificacao();

        Console.WriteLine($"Como posso ajudar {pessoa.Nome}?");)

        Console.WriteLine("1 - Deposito");
        Console.WriteLine("2 - Saque");
        Console.WriteLine("3 - Sair");


        int opt = int.Parse(Console.ReadLine());

        switch (opt)
        {
            case 1:
                break;
            case 2:
                break;
            case 3:
                break;
            default:
                                break;
        }
    }

    static Pessoa Identificacao()
    {
        var pessoa = new Pessoa();

        Console.WriteLine("Seu número de identificação:");
        pessoa.Id = int.Parse(Console.ReadLine());

        Console.WriteLine("Seu nome:");
        pessoa.Nome = Console.ReadLine();

        Console.WriteLine("Seu CPF:");
        pessoa.Cpf = Console.ReadLine();
        Console.Clear();

        Console.WriteLine($"Como posso ajudar {pessoa.Nome}?");
        Console.ReadKey();
        
        return pessoa;
    }
}