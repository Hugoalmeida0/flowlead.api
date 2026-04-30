-- Criar sequência específica para followups (se ainda não existir)
CREATE SEQUENCE IF NOT EXISTS followups_id_seq START WITH 1 INCREMENT BY 1;

CREATE TABLE IF NOT EXISTS followups (
    id BIGINT PRIMARY KEY DEFAULT nextval('followups_id_seq'),
    lead_id BIGINT NOT NULL,
    data_contato TIMESTAMP NOT NULL,
    motivo VARCHAR(100) NOT NULL,
    observacao VARCHAR(255),
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_followup_lead FOREIGN KEY (lead_id)
    REFERENCES leads(id)
);
