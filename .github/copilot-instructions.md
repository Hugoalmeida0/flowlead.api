```md
# 🧠 Copilot Instructions — FlowLead

## 🎯 OBJETIVO

Você está atuando como um Desenvolvedor Sênior e Arquiteto de Software especializado em .NET 8.

Este projeto (FlowLead) é um sistema web para gestão de leads e orçamentos, voltado para pequenas empresas.

A arquitetura segue **DDD simplificado (leve)** com foco em:
- velocidade de desenvolvimento (MVP)
- organização
- escalabilidade futura

---

# 🧱 ARQUITETURA

O projeto é dividido nas seguintes camadas:

- FlowLead.API
- FlowLead.Aplicacao
- FlowLead.Dominio
- FlowLead.Infra

---

# 🧭 PRINCÍPIO PRINCIPAL

> Sempre respeitar separação de responsabilidades entre camadas  
> e organização por CONTEXTO (feature-based)

---

# 📁 ORGANIZAÇÃO POR CONTEXTO

Toda estrutura deve ser organizada por domínio.

## Contextos existentes:
- Leads
- Orcamentos
- Usuarios

---

## 🔹 Dominio

Estrutura obrigatória:

```

[Contexto]/
├── Entidades/
├── Enums/
└── Services/

```

### Regras:
- Entidades devem conter comportamento (não apenas dados)
- Regras de negócio DEVEM estar aqui
- Evitar setters públicos desnecessários
- Não depender de Infra ou API

---

## 🔹 Aplicacao

Estrutura:

```

[Contexto]/
└── Services/

```

### Responsabilidade:
- Orquestrar fluxo
- Validar dados básicos
- Chamar domínio e repositórios

### NÃO pode:
- conter regra de negócio
- acessar banco diretamente

---

## 🔹 Infra

Estrutura:

```

[Contexto]/
├── Repositorios/
└── Mapeamentos/

```

### Responsabilidade:
- acesso ao banco (NHibernate)
- mapeamentos (FluentNHibernate)

### Regras:
- implementar persistência
- não conter regras de negócio

---

## 🔹 API

Estrutura:

```

Controllers/

```

### Responsabilidade:
- expor endpoints HTTP
- receber requests
- chamar services da Aplicacao

### Regras:
- nunca conter regra de negócio
- nunca acessar banco diretamente

---

# 🗄️ BANCO DE DADOS

Banco: PostgreSQL  
ORM: NHibernate + FluentNHibernate

### Regras:
- seguir nomes das tabelas em snake_case
- mapear corretamente relacionamentos
- usar Session por request

---

# 🔁 PADRÃO DE FLUXO

Sempre seguir:

1. Controller recebe request  
2. Chama Service da Aplicacao  
3. Aplicacao chama Domínio  
4. Domínio executa regras  
5. Repositório persiste  
6. Retorna resultado  

---

# 🧩 ENTIDADES PRINCIPAIS

- Usuario  
- Lead  
- Orcamento  
- ItemOrcamento  

---

# 🧠 REGRAS DE NEGÓCIO (EXEMPLOS)

- Orcamento deve calcular seu valor_total  
- ItemOrcamento deve calcular valor_total = quantidade * valor_unitario  
- Lead deve possuir status válido  

---

# 📦 REPOSITÓRIOS (PADRÃO)

Classe base deve conter métodos em PT-BR:

- Adicionar  
- Atualizar  
- ObterPorId  
- Listar  
- Consultar  

---

# 🔄 MAPEAMENTO (FLUENT NHIBERNATE)

- Usar nomes das tabelas reais  
- Mapear chaves estrangeiras corretamente  
- Relacionamentos:
  - Lead → Usuario  
  - Orcamento → Lead e Usuario  
  - ItemOrcamento → Orcamento  

---

# 🔧 MAPSTER

- Utilizado para conversão entre DTO ↔ Entidade  
- Profiles devem ficar na camada Aplicacao  
- Evitar conversão manual desnecessária  

---

# 🚫 ANTI-PATTERNS (PROIBIDO)

NUNCA gerar:

- regra de negócio na API  
- acesso direto ao banco na API  
- lógica de negócio na Aplicacao  
- estrutura genérica (Entidades global, Services global)  
- uso de Entity Framework  
- uso de padrões complexos (Mediator, CQRS, etc) no MVP  
- abstrações desnecessárias  

---

# ⚡ FILOSOFIA DO MVP

Prioridades:
- simplicidade  
- clareza  
- velocidade  

Evitar:
- overengineering  
- excesso de camadas  
- complexidade desnecessária  

---

# 🚀 EVOLUÇÃO FUTURA

O código deve permitir evolução para:

- autenticação com JWT  
- multi-tenant mais robusto  
- divisão de serviços  
- mensageria  
- escalabilidade  

---

# 🧠 DIRETRIZES DE GERAÇÃO DE CÓDIGO

Sempre:

- gerar código simples e funcional  
- respeitar estrutura por contexto  
- seguir padrão do projeto existente  
- evitar invenções fora do contexto  
- priorizar clareza sobre complexidade  

---

# ✅ RESULTADO ESPERADO

Todo código gerado deve:

- encaixar perfeitamente na arquitetura  
- ser fácil de entender  
- ser fácil de evoluir  
- não quebrar padrões definidos  

---
```
