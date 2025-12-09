using Application;
using Application.Services;
using bancoFramework.Interfaces;
using bancoFramework.Service;
using Domain.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Repository;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace bancoFramework.DI
{
    public static class DependencyInjector
    {

        public static IServiceCollection addInfrastructure(IServiceCollection services)
        {
            services.AddScoped<ICalculo, Calculo>();
            services.AddKeyedScoped<IClienteRepository, ClienteEFRepository>("ef");
            services.AddKeyedScoped<IClienteRepository, ClienteDapperRepository>("dapper");
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<ITerminalService, TerminalService>();
            services.AddDbContext<AppDbContext>();
            services.AddScoped<IDbConnection>(sp => new SqlConnection("Server=(localdb)\\MSSQLLocalDB; Database=ConsoleFrame; Integrated Security=True;TrustServerCertificate=True"));

            return services;
        }
    }
}
