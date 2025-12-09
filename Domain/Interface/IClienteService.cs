using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interface
{
     public interface IClienteService
    {
        Task Depositar(Cliente cliente , decimal valor);
        Task Sacar(Cliente cliente, decimal valor);

        Task<Cliente> CadastrarCliente(int id, string nome, string cpf, decimal saldoInicial);
    }
}
