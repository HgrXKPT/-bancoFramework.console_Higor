using Domain.Interface;
using Domain.Model;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Repository
{
    public class ClienteEFRepository : IClienteRepository
    {

     
        private readonly AppDbContext _context;

        public ClienteEFRepository( AppDbContext context)

        {
            _context = context;
        }

        public async Task<Cliente> GetClienteById(int id)
        {
            var cliente = await _context.Cliente.FindAsync(id);
            return cliente;
        }

        public async Task<Cliente> CadastrarCliente(Cliente cliente)
        {
            var result = await _context.Cliente.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Cliente> AtualizarSaldo(Cliente cliente)
        {
            var result = _context.Cliente.Update(cliente);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

    }
}