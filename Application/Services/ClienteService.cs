using Domain.Interface;
using Domain.Model;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly ICalculo _calculo;
        private readonly IClienteRepository _clienteEfRepository;
        private readonly IClienteRepository _clienteDapperRepository;
        public ClienteService(
            ICalculo calculo, 
            [FromKeyedServices("ef")]IClienteRepository clienteEfRepository,
            [FromKeyedServices("dapper")] IClienteRepository clienteDapperRepository
            ) 
        {
        _calculo = calculo;
        _clienteDapperRepository = clienteDapperRepository;
        _clienteEfRepository = clienteEfRepository;
        }
        public async Task Depositar(Cliente cliente, decimal valor)
        {

            if(valor <=0)
            {
                throw new ArgumentException("O valor do depósito deve ser maior que zero.");
            }

            cliente.Saldo = _calculo.Soma(cliente.Saldo, valor);

            await _clienteDapperRepository.AtualizarSaldo(cliente);


        }

        public async Task Sacar(Cliente cliente, decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do saque deve ser maior que zero.");
            }
            if (cliente.Saldo < valor)
            {
                throw new InvalidOperationException("Saldo insuficiente para o saque.");
            }
            cliente.Saldo = _calculo.Subtracao(cliente.Saldo, valor);
            await _clienteDapperRepository.AtualizarSaldo(cliente);
        }

       public async Task<Cliente> CadastrarCliente(int id, string nome, string cpf, decimal saldoInicial)
        {
            Verificador validador = new Verificador();
            
                List<string> errors = new List<string>();             

                if (!validador.ValidarCpf(cpf))
                {
                    errors.Add("CPF inválido");
                }
                if (saldoInicial < 0)
                {
                    errors.Add("Saldo inválido");
                }

            Cliente novoCliente = new Cliente
            {
                Id = id,
                Nome = nome,
                Cpf = cpf,
                Saldo = saldoInicial
            };


                if (errors.Count > 0)
                {
                    throw new ArgumentException(string.Join(", ", errors));
                }
    
            

            Console.Clear();

            await _clienteDapperRepository.CadastrarCliente(novoCliente);

            return novoCliente;
        }
    }
}
