-- PostgreSQL: Seed initial stages
-- This must run BEFORE 004_add_crm_columns_to_leads.sql to ensure stages exist for foreign key population

INSERT INTO stages (nome, ordem)
SELECT 'Backlog', 1
WHERE NOT EXISTS (SELECT 1 FROM stages WHERE nome = 'Backlog');

INSERT INTO stages (nome, ordem)
SELECT 'Em contato', 2
WHERE NOT EXISTS (SELECT 1 FROM stages WHERE nome = 'Em contato');

INSERT INTO stages (nome, ordem)
SELECT 'Proposta', 3
WHERE NOT EXISTS (SELECT 1 FROM stages WHERE nome = 'Proposta');

INSERT INTO stages (nome, ordem)
SELECT 'Fechado', 4
WHERE NOT EXISTS (SELECT 1 FROM stages WHERE nome = 'Fechado');

INSERT INTO stages (nome, ordem)
SELECT 'Recusado', 5
WHERE NOT EXISTS (SELECT 1 FROM stages WHERE nome = 'Recusado');
