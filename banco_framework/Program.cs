using Application;
using Application;
using Domain.Interface;
using Domain.Model;
using System.ComponentModel.DataAnnotations;
using System.Xml;

internal class Program
{
    private static void Main(string[] args)
    {
        float valor;
        Console.Clear();
        Console.WriteLine("Seja bem vindo ao banco Framework");
        Console.WriteLine("Por favor, identifique-se");

        ICalculo calculo = new Calculo();

        var pessoa = Identificacao(calculo);
        int opt = 0;
        try
        {
            while (opt != 3)
            {
                Console.WriteLine($"----Seja bem vindo {pessoa.Nome} seu saldo atual é {pessoa.Saldo}---- ");

                Console.WriteLine("1 - Deposito");
                Console.WriteLine("2 - Saque");
                Console.WriteLine("3 - Sair");

                opt = int.Parse(Console.ReadLine());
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
                        Console.WriteLine("Obrigado por usar o banco framework");
                        break;
                    default:
                        break;
                }
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Saldo invalido");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocorreu um erro: " + ex.Message);
        }

        static Cliente Identificacao(ICalculo calculo)
        {
            Verificador validador = new Verificador();
            
            bool err = true;
            Cliente pessoa = null;

            while (err == true)
            {
                List<string> errors = new List<string>();

                pessoa = new Cliente(calculo);


                Console.WriteLine("Seu número de identificação:");
                pessoa.Id = int.Parse(Console.ReadLine());

                Console.WriteLine("Seu nome:");
                pessoa.Nome = Console.ReadLine();

                Console.WriteLine("Seu CPF:");
                pessoa.Cpf = Console.ReadLine();
                if (!validador.ValidarCpf(pessoa.Cpf))
                {
                    errors.Add("CPF inválido");
                }



                Console.WriteLine("Seu saldo:");
                var saldo = float.TryParse(Console.ReadLine(), out float result);
                if (saldo == false)
                {
                    errors.Add("Saldo inválido");
                }
                pessoa.Depositar(result);

                if (errors.Count > 0)
                {

                    foreach (var error in errors)
                    {
                        Console.WriteLine(error);
                    }
                    Console.WriteLine("Pedimos os dados novamente");
                    Console.WriteLine("Pressione qualquer tecla para avançar.");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Cadastro validado com sucesso");
                    break;
                }

                    
                break;
            }
           

            Console.Clear();

            return pessoa;
        }

    }
}