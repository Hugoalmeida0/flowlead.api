# flowlead.api

API de CRM de leads: cadastro, funil (pipeline), movimentação entre etapas, histórico, notas, follow-ups e agenda.

.NET 10 · ASP.NET Core · NHibernate · PostgreSQL · Mapster · xUnit

## Estrutura

| Projeto | Papel |
| --- | --- |
| `FlowLead.API` | controllers e configuração |
| `FlowLead.Aplicacao` | serviços e handlers |
| `FlowLead.Dominio` | entidades, regras e contratos de repositório |
| `FlowLead.Infra` | mapeamentos e repositórios NHibernate |
| `FlowLead.Dominio.Tests` | testes de domínio |

## Como rodar

Requisitos: .NET SDK 10 e um banco PostgreSQL com os scripts de `scripts/` aplicados.

A string de conexão não fica no repositório. Defina por variável de ambiente:

```bash
export ConnectionStrings__PostgreSql="Host=<host>;Port=5432;Database=<banco>;Username=<usuario>;Password=<senha>"
dotnet run --project FlowLead.API --launch-profile http
```

Swagger (ambiente de desenvolvimento): http://localhost:5201/swagger

## Testes

```bash
dotnet test FlowLead.Dominio.Tests
```

## Endpoints

| Rota | Métodos |
| --- | --- |
| `/leads` | GET, POST |
| `/leads/{id}` | GET, PUT, DELETE |
| `/leads/{id}/mover` | PATCH |
| `/leads/{id}/historico` | GET |
| `/leads/{id}/notas` | POST |
| `/pipeline` | GET |
| `/followups` | GET, POST |
| `/followups/{id}` | DELETE |
| `/agenda` | GET |
| `/usuarios` | POST |
