## Meu primeiro projeto PDI

(bancoframework.console) - c#

## Script BD

Dentro do csproj Repository -> AppDbContext, mudar a connectinString para a do seu servidor SqlServer:

Rodar no terminal do Repository: dotnet ef migrations add "[Nome da sua migration]" -> dotnet ef database update

Pronto, database rodando já.
