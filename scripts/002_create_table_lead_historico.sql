-- PostgreSQL-compatible creation for lead_historico using sequence
CREATE SEQUENCE IF NOT EXISTS lead_historico_id_seq START WITH 1 INCREMENT BY 1;

CREATE TABLE IF NOT EXISTS lead_historico (
    id BIGINT PRIMARY KEY DEFAULT nextval('lead_historico_id_seq'),
    lead_id BIGINT NOT NULL,
    tipo VARCHAR(50) NOT NULL,
    descricao TEXT NULL,
    data TIMESTAMP NOT NULL DEFAULT now(),
    usuario_id BIGINT NULL
);

ALTER TABLE lead_historico
    ADD CONSTRAINT fk_lead_historico_lead FOREIGN KEY (lead_id) REFERENCES leads(id);

ALTER TABLE lead_historico
    ADD CONSTRAINT fk_lead_historico_usuario FOREIGN KEY (usuario_id) REFERENCES usuarios(id);
