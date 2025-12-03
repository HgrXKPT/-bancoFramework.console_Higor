using Domain.Interface;
using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly ICalculo _calculo;
        private readonly IClienteRepository _clienteRepository;
        public ClienteService(ICalculo calculo, IClienteRepository clienteRepository) {
        _calculo = calculo;
        _clienteRepository = clienteRepository;
        }
        public async Task Depositar(Cliente cliente, decimal valor)
        {

            if(valor <=0)
            {
                throw new ArgumentException("O valor do depósito deve ser maior que zero.");
            }

            cliente.Saldo = _calculo.Soma(cliente.Saldo, valor);

            await _clienteRepository.AtualizarSaldo(cliente);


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
            await _clienteRepository.AtualizarSaldo(cliente);
        }
    }
}
