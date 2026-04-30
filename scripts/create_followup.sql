CREATE TABLE followups (
    id SERIAL PRIMARY KEY,
    lead_id INT NOT NULL,
    data_contato TIMESTAMP NOT NULL,
    motivo VARCHAR(100) NOT NULL,
    observacao VARCHAR(255),
    criado_em TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_followup_lead FOREIGN KEY (lead_id)
    REFERENCES leads(id)
);
