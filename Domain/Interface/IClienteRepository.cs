using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IClienteRepository
    {
        Task<Cliente> GetClienteById(int id);
        Task<Cliente> CadastrarCliente(Cliente cliente);

        Task<Cliente> AtualizarSaldo(Cliente cliente);
    }
}
