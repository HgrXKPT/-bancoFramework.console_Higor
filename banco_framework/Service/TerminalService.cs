using bancoFramework.Interfaces;
using Domain.Interface;
using Domain.Model;
using Microsoft.Extensions.DependencyInjection;


namespace bancoFramework.Service
{
    public class TerminalService : ITerminalService
    {
        private readonly IClienteRepository _clienteEfRepository;
        private readonly IClienteRepository _clienteDapperRepository;
        private readonly IClienteService _clienteService;

        public TerminalService(
            [FromKeyedServices("ef")]IClienteRepository clienteEfRepository,
            [FromKeyedServices("dapper")]IClienteRepository clienteDapperRepository,
            IClienteService clienteService
            )
        {
            _clienteEfRepository = clienteEfRepository;
            _clienteDapperRepository = clienteDapperRepository;
            _clienteService = clienteService;
        }

        public async Task Iniciar()
        {
            Console.Clear();
            Console.WriteLine("Seja bem vindo ao banco Framework");

            var cliente = await Identificacao();
            await MenuOperacoes(cliente);
        }

        private async Task MenuOperacoes(Cliente cliente)
        {
            decimal valor;
            int chose = 0;
            try
            {
                while (chose != 3)
                {
                    Console.WriteLine($"----Seja bem vindo {cliente.Nome} seu saldo atual é {cliente.Saldo}---- ");

                    Console.WriteLine("1 - Deposito");
                    Console.WriteLine("2 - Saque");
                    Console.WriteLine("3 - Sair");

                    chose = int.Parse(Console.ReadLine());
                    Console.Clear();

                    switch (chose)
                    {
                        case 1:
                            Console.WriteLine("Digite o valor:");
                            if(!decimal.TryParse(Console.ReadLine(), out valor))
                            {
                                Console.WriteLine("Valor de deposito invalido... Aperte qualquer tecla para continuar");
                                Console.ReadKey();
                                continue;

                            }

                            await _clienteService.Depositar(cliente, valor);

                            Console.WriteLine($"Saldo atual é {cliente.Saldo}");
                            break;
                        case 2:
                            Console.WriteLine("Digite o valor:");
                            if(!decimal.TryParse(Console.ReadLine(), out valor))
                            {
                                Console.WriteLine("Valor de deposito invalido... Aperte qualquer tecla para continuar");
                                Console.ReadKey();
                                continue;
                            }


                            await _clienteService.Sacar(cliente, valor);

                            Console.WriteLine($"Saldo atual é {cliente.Saldo}");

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
        }

        private async Task<Cliente> Identificacao()
        {

            while (true)
            {
                Console.WriteLine("Digite seu número de identificação:");
                if(!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Id invalido... Digite o Id novamente");
                    continue;
                }
                

                var existingClient = await _clienteEfRepository.GetClienteById(id);

                if (existingClient != null)
                {
                    return existingClient;
                }

                Console.WriteLine("Digite seu nome: ");
                string nome = Console.ReadLine();

                Console.WriteLine("Digite seu Cpf");
                string cpf = Console.ReadLine();

                Console.WriteLine("Digite seu saldo atual");
                if(!decimal.TryParse(Console.ReadLine(), out decimal saldo))
                {
                    Console.WriteLine("Saldo invalido... Digite qualquer tecla para continuar");
                    Console.ReadKey();
                    continue;
                }
                

                try
                {
                    var cliente = await _clienteService.CadastrarCliente(id, nome, cpf, saldo);
                    return cliente;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Ocorreu um erro: " + ex.Message);
                    continue;

                }


            }
        }
    }
}
