-- PostgreSQL: Add CRM-related columns to leads table
ALTER TABLE leads
    ADD COLUMN IF NOT EXISTS stage_id BIGINT NULL,
    ADD COLUMN IF NOT EXISTS origem VARCHAR(100) NULL,
    ADD COLUMN IF NOT EXISTS responsavel_id BIGINT NULL,
    ADD COLUMN IF NOT EXISTS data_atualizacao TIMESTAMP NOT NULL DEFAULT now(),
    ADD COLUMN IF NOT EXISTS ativo BOOLEAN NOT NULL DEFAULT true;

-- Trigger to update data_atualizacao on row update
CREATE OR REPLACE FUNCTION update_data_atualizacao()
RETURNS TRIGGER AS $$
BEGIN
    NEW.data_atualizacao = now();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_trigger WHERE tgname = 'trg_update_data_atualizacao_leads') THEN
        CREATE TRIGGER trg_update_data_atualizacao_leads
        BEFORE UPDATE ON leads
        FOR EACH ROW
        EXECUTE FUNCTION update_data_atualizacao();
    END IF;
END$$;
