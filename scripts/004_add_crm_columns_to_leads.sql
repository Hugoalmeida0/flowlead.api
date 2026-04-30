-- Populate stage_id with first available stage if NULL
-- Note: Run this AFTER 004_seed_stages.sql to ensure stages exist
UPDATE leads
SET stage_id = (
    SELECT id
    FROM stages
    ORDER BY ordem
    LIMIT 1
)
WHERE stage_id IS NULL;

ALTER TABLE leads
    ALTER COLUMN stage_id SET NOT NULL;

-- Add foreign keys
ALTER TABLE leads
    ADD CONSTRAINT IF NOT EXISTS fk_leads_stage FOREIGN KEY (stage_id) REFERENCES stages(id);

ALTER TABLE leads
    ADD CONSTRAINT IF NOT EXISTS fk_leads_responsavel FOREIGN KEY (responsavel_id) REFERENCES usuarios(id);
