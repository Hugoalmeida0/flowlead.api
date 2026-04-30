-- PostgreSQL-compatible creation using sequence
CREATE SEQUENCE IF NOT EXISTS stages_id_seq START WITH 1 INCREMENT BY 1;

CREATE TABLE IF NOT EXISTS stages (
    id INT PRIMARY KEY DEFAULT nextval('stages_id_seq'),
    nome VARCHAR(100) NOT NULL,
    ordem INT NOT NULL
);
