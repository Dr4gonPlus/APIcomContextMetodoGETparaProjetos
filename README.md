# API de Projetos

API REST desenvolvida em ASP.NET Core para listar projetos cadastrados no SQL Server usando Entity Framework Core, `DbContext` e um repositório.

## Requisitos

- .NET SDK 8.0 ou superior
- SQL Server e SQL Server Management Studio (SSMS)

## Banco de dados

1. Abra o SSMS e conecte-se à instância do SQL Server.
2. Abra o arquivo `cria-db.sql`.
3. Execute o script para criar o banco `ExoApi`, a tabela `Projetos` e os registros de exemplo.

Por padrão, a API usa a instância `localhost\SQLEXPRESS`. Se a sua instalação utilizar outra instância, altere a connection string em `Exo.WebApi/appsettings.json`.

## Executar o projeto

No terminal, a partir da raiz do repositório, execute:

```powershell
dotnet restore Exo.WebApi\Exo.WebApi.csproj
dotnet build Exo.WebApi\Exo.WebApi.csproj
dotnet run --project Exo.WebApi\Exo.WebApi.csproj
```

## Testar no navegador

Com a API em execução, acesse:

```text
http://localhost:5038/api/projetos
```

O endpoint retorna os projetos cadastrados em formato JSON.

## Estrutura principal

- `Contexts/ExoContext.cs`: configuração do contexto do Entity Framework Core.
- `Models/Projeto.cs`: entidade correspondente à tabela `Projetos`.
- `Repositories/ProjetoRepository.cs`: consulta os projetos no banco.
- `Controllers/ProjetosController.cs`: expõe o método `GET /api/projetos`.