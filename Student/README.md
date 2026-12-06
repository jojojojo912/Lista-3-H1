# Student API

API ASP.NET Core com CRUD de professores e persistência em SQLite. Ao iniciar pela primeira vez, o Entity Framework cria o arquivo `student.db` e a tabela `Teacher`.

## Executar

```powershell
dotnet restore
dotnet run
```

O projeto usa .NET 10 e `Microsoft.EntityFrameworkCore.Sqlite` 10.0.0. Se o NuGet não estiver acessível, restaure o pacote antes de executar.

## Rotas

| Método | Rota | Ação |
| --- | --- | --- |
| POST | `/api/teacher` | Inserir professor |
| GET | `/api/teacher` | Listar todos |
| GET | `/api/teacher/{id}` | Buscar por ID |
| PUT | `/api/teacher/{id}` | Atualizar professor |
| DELETE | `/api/teacher/{id}` | Remover professor |

O professor possui `id`, `name`, `eMail`, `urlLattes` e `dataAdmissao`. Exemplos das requisições estão em `Student.http`.
