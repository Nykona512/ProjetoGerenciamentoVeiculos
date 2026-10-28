-- 1. Marcas
CREATE TABLE IF NOT EXISTS marca (
    codigo SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    CONSTRAINT ck_marca_nome_preenchido CHECK (TRIM(nome) <> '')
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_marca_nome
    ON marca (LOWER(TRIM(nome)));

-- 2. Veiculos
CREATE TABLE IF NOT EXISTS veiculo (
    codigo SERIAL PRIMARY KEY,
    placa VARCHAR(10) NOT NULL,
    modelo VARCHAR(100) NOT NULL,
    ano INTEGER NOT NULL,
    marca_codigo INTEGER NOT NULL,
    tipo VARCHAR(10) NOT NULL,

    CONSTRAINT ck_veiculo_placa CHECK (TRIM(placa) <> ''),
    CONSTRAINT ck_veiculo_modelo CHECK (TRIM(modelo) <> ''),
    CONSTRAINT ck_veiculo_ano_minimo CHECK (ano >= 1950),
    CONSTRAINT ck_veiculo_tipo CHECK (tipo IN ('CARRO', 'MOTO')),
    CONSTRAINT fk_veiculo_marca FOREIGN KEY (marca_codigo)
        REFERENCES marca(codigo) ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_veiculo_placa
    ON veiculo (UPPER(TRIM(placa)));

-- 3. Log de transacoes
CREATE TABLE IF NOT EXISTS log_transacao (
    codigo SERIAL PRIMARY KEY,
    veiculo_codigo INTEGER NOT NULL,
    operacao VARCHAR(10) NOT NULL,
    data_hora TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT ck_log_operacao CHECK (operacao IN ('INSERT', 'UPDATE', 'DELETE'))
);

-- O campo veiculo_codigo do log NAO possui chave estrangeira.
-- Assim, o registro de auditoria continua existindo apos excluir o veiculo.

-- 4. Validacao do ano atual: check nao deve depender do relogio.
-- A trigger verifica o limite dinamico em cada insert e update.
CREATE OR REPLACE FUNCTION validar_ano_veiculo()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.ano > EXTRACT(YEAR FROM CURRENT_DATE)::INTEGER THEN
        RAISE EXCEPTION 'Ano do veiculo nao pode ser maior que o ano atual.'
            USING ERRCODE = '23514';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS tg_validar_ano_veiculo ON veiculo;

CREATE TRIGGER tg_validar_ano_veiculo
BEFORE INSERT OR UPDATE ON veiculo
FOR EACH ROW
EXECUTE FUNCTION validar_ano_veiculo();

-- 5. Historico automatico de alteracoes em veiculos
CREATE OR REPLACE FUNCTION registrar_log_veiculo()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'DELETE' THEN
        INSERT INTO log_transacao (veiculo_codigo, operacao)
        VALUES (OLD.codigo, TG_OP);
    ELSE
        INSERT INTO log_transacao (veiculo_codigo, operacao)
        VALUES (NEW.codigo, TG_OP);
    END IF;

    RETURN NULL; -- O retorno e ignorado em triggers AFTER.
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS tg_log_veiculo ON veiculo;

CREATE TRIGGER tg_log_veiculo
AFTER INSERT OR UPDATE OR DELETE ON veiculo
FOR EACH ROW
EXECUTE FUNCTION registrar_log_veiculo();
