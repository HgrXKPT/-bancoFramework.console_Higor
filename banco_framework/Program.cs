using Application;
using Domain.Interface;
using Domain.Model;
using Microsoft.Extensions.DependencyInjection;
using Repository;
using bancoFramework.Interfaces;
using bancoFramework.Service;
using Application.Services;

public class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddScoped<ICalculo, Calculo>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<ITerminalService, TerminalService>();
        services.AddDbContext<AppDbContext>();

        var provider = services.BuildServiceProvider();

        using(var scope = provider.CreateScope())
        {
            var terminal = scope.ServiceProvider.GetRequiredService<ITerminalService>();

            await terminal.Iniciar();
        }
    }
  
}