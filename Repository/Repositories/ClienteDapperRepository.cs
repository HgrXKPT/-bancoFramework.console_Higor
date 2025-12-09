using Dapper;
using Domain.Interface;
using Domain.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Repository.Repositories
{
    public class ClienteDapperRepository : IClienteRepository
    {
        const string Discriminator = "Teste";

        private readonly IDbConnection _dbConnection;

        public ClienteDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        public async Task<Cliente> GetClienteById(int id)
        {
            var sql = "SELECT * FROM Pessoa WHERE Id = @Id";
            var cliente = await _dbConnection.QueryFirstOrDefaultAsync<Cliente>(sql, new { Id = id });

            return cliente;
        }
    

    public async Task<Cliente> CadastrarCliente(Cliente cliente)
        {
            var sql = $"INSERT INTO Pessoa (Id, Nome, Cpf, Discriminator, Saldo) VALUES (@Id, @Nome, @Cpf, @Discriminator = Discriminator, @Saldo)";
            var linhasAfetadas = await _dbConnection.ExecuteAsync(sql, cliente);

            if(linhasAfetadas == 0)
            {
                throw new Exception("Não foi possivel cadastrar cliente");
            }

            return cliente;
        }
    public async Task<Cliente> AtualizarSaldo(Cliente cliente)
        {
            var sql = "UPDATE Pessoa SET Saldo = @Saldo WHERE Id = @Id";
            var linhasAfetadas = await _dbConnection.ExecuteAsync(sql, cliente);
            if(linhasAfetadas == 0)
            {
                throw new Exception("Saldo não atualizado");
            }

            return cliente;


        }
    } 
}
