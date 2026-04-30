# 🤖 FlowLead Agents

Este arquivo documenta os agents disponíveis para trabalhar no FlowLead.

## Available Agents

### backend

**Especialista em** backend .NET, API, database, e infraestrutura.

**Use quando:**

- Trabalhar com `FlowLead.API`, `FlowLead.Aplicacao`, `FlowLead.Dominio`, `FlowLead.Infra`
- Modificar controllers, services, repositórios, ou entidades
- Fazer mudanças no PostgreSQL, migrations, ou NHibernate
- Configurar Docker, Render deploys, ou CI/CD
- Bugs ou features no backend

**Comando:** Use `@backend` ou invoque o agent backend diretamente.

---

### frontend

**Especialista em** React, TanStack Router, TypeScript, componentes UI, e estado da aplicação.

**Use quando:**

- Trabalhar com `flowlead.site/src/` (React components, pages, routing)
- Modificar componentes, hooks, ou layout
- Integrar com API backend em `src/services/api.ts`
- Fazer mudanças no Vite, ESLint, ou build config
- Bugs ou features no frontend

**Comando:** Use `@frontend` ou invoque o agent frontend diretamente.

---

## How to Use

Em uma conversa, você pode invocar um agent específico com `@agent-name` ou solicitando explicitamente:

```
@backend
Implementar nova camada de usuários no domínio
```

```
@frontend
Criar um novo diálogo para editar leads
```

---

## Agent Boundaries

- **backend** não toca em código frontend ou UI
- **frontend** não toca em código backend ou API
- Ambos respeitam a arquitetura e convenções do projeto

Se uma tarefa envolver ambos os lados, considere dividir em dois requests separados ou trabalhar manualmente entre agentes.
