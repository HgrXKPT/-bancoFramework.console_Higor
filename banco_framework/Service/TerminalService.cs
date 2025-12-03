using Application;
using bancoFramework.Interfaces;
using Domain.Interface;
using Domain.Model;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace bancoFramework.Service
{
    public class TerminalService : ITerminalService
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IServiceProvider _serviceProvider;
        private readonly IClienteService _clienteService;

        public TerminalService(IClienteRepository clienteRepository, IServiceProvider serviceProvider, IClienteService clienteService)
        {
            _clienteRepository = clienteRepository;
            _serviceProvider = serviceProvider;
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

                    chose= int.Parse(Console.ReadLine());
                    Console.Clear();

                    switch (chose)
                    {
                        case 1:
                            Console.WriteLine("Digite o valor:");

                            valor = decimal.Parse(Console.ReadLine());
                            await _clienteService.Depositar(cliente, valor);

                            Console.WriteLine($"Saldo atual é {cliente.Saldo}");
                            break;
                        case 2:
                            Console.WriteLine("Digite o valor:");
                            valor = decimal.Parse(Console.ReadLine());
                            //cliente.Sacar(valor);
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
            Verificador validador = new Verificador();

            Cliente cliente = new Cliente();

            while (true)
            {
                List<string> errors = new List<string>();

                Console.WriteLine("Seu número de identificação:");
                int id = int.Parse(Console.ReadLine());

                var existingClient = await _clienteRepository.GetClienteById(id);

                if (existingClient != null)
                {
                    return existingClient;
                }

                cliente.Id = id;

                Console.WriteLine("Seu nome:");
                cliente.Nome = Console.ReadLine();

                Console.WriteLine("Seu CPF:");
                cliente.Cpf = Console.ReadLine();
                if (!validador.ValidarCpf(cliente.Cpf))
                {
                    errors.Add("CPF inválido");
                }

                Console.WriteLine("Seu saldo:");
                var saldo = decimal.TryParse(Console.ReadLine(), out decimal result);
                if (saldo == false)
                {
                    errors.Add("Saldo inválido");
                }
                await _clienteService.Depositar(cliente, result);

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
            }

            Console.Clear();

            await _clienteRepository.CadastrarCliente(cliente);

            return cliente;
        }
    }
}
