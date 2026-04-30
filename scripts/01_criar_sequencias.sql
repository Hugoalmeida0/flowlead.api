-- Script para criar sequências no PostgreSQL
-- Execute este script antes de usar a aplicação

-- Criar sequências para geradores de ID
CREATE SEQUENCE IF NOT EXISTS usuarios_id_seq START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE IF NOT EXISTS leads_id_seq START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE IF NOT EXISTS orcamentos_id_seq START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE IF NOT EXISTS itens_orcamento_id_seq START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE IF NOT EXISTS stages_id_seq START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE IF NOT EXISTS lead_historico_id_seq START WITH 1 INCREMENT BY 1;
CREATE SEQUENCE IF NOT EXISTS followups_id_seq START WITH 1 INCREMENT BY 1;
-- Sequência padrão usada por alguns geradores do NHibernate
CREATE SEQUENCE IF NOT EXISTS hibernate_sequence START WITH 1 INCREMENT BY 1;

-- Tabela de Usuários
CREATE TABLE IF NOT EXISTS usuarios (
    id BIGINT PRIMARY KEY DEFAULT nextval('usuarios_id_seq'),
    nome VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    senha_hash VARCHAR(255) NOT NULL,
    data_criacao TIMESTAMP NOT NULL
);

-- Tabela de Leads
CREATE TABLE IF NOT EXISTS leads (
    id BIGINT PRIMARY KEY DEFAULT nextval('leads_id_seq'),
    usuario_id BIGINT NOT NULL REFERENCES usuarios(id),
    nome VARCHAR(150) NOT NULL,
    telefone VARCHAR(20) NOT NULL,
    email VARCHAR(150),
    descricao TEXT,
    status VARCHAR(50) NOT NULL,
    data_criacao TIMESTAMP NOT NULL
);

-- Tabela de Orçamentos
CREATE TABLE IF NOT EXISTS orcamentos (
    id BIGINT PRIMARY KEY DEFAULT nextval('orcamentos_id_seq'),
    usuario_id BIGINT NOT NULL REFERENCES usuarios(id),
    lead_id BIGINT NOT NULL REFERENCES leads(id),
    valor_total DECIMAL(18, 2) NOT NULL,
    status VARCHAR(50) NOT NULL,
    data_criacao TIMESTAMP NOT NULL
);

-- Tabela de Itens de Orçamento
CREATE TABLE IF NOT EXISTS itens_orcamento (
    id BIGINT PRIMARY KEY DEFAULT nextval('itens_orcamento_id_seq'),
    orcamento_id BIGINT NOT NULL REFERENCES orcamentos(id),
    descricao VARCHAR(255) NOT NULL,
    quantidade DECIMAL(18, 2) NOT NULL,
    valor_unitario DECIMAL(18, 2) NOT NULL,
    valor_total DECIMAL(18, 2) NOT NULL
);

-- Criar índices para melhor performance
CREATE INDEX IF NOT EXISTS idx_leads_usuario_id ON leads(usuario_id);
CREATE INDEX IF NOT EXISTS idx_orcamentos_usuario_id ON orcamentos(usuario_id);
CREATE INDEX IF NOT EXISTS idx_orcamentos_lead_id ON orcamentos(lead_id);
CREATE INDEX IF NOT EXISTS idx_itens_orcamento_orcamento_id ON itens_orcamento(orcamento_id);
