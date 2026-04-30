-- Garantir coluna stage_id
ALTER TABLE leads
ADD stage_id INT NOT NULL DEFAULT 0;

-- (Opcional) Remover coluna status
-- ALTER TABLE leads DROP COLUMN status;

-- Adicionar proximo_contato_em
ALTER TABLE leads
ADD proximo_contato_em TIMESTAMP NULL;
