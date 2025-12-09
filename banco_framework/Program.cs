
using Microsoft.Extensions.DependencyInjection;

using bancoFramework.Interfaces;
using Microsoft.Extensions.Hosting;
using bancoFramework.DI;



public class Program
{
    static async Task Main(string[] args)
    {

        IHost host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                DependencyInjector.addInfrastructure(services);
            })
            .Build();



        using(var scope = host.Services.CreateScope())
        {
            var terminal = scope.ServiceProvider.GetRequiredService<ITerminalService>();

            await terminal.Iniciar();
        }
    }
  
}