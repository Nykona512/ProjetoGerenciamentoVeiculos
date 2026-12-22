-- Execute no banco de destino. O Compose cria o banco antes de executar este arquivo.
BEGIN;

CREATE TABLE IF NOT EXISTS marca (
    codigo SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    CONSTRAINT ck_marca_nome_preenchido CHECK (TRIM(nome) <> '')
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_marca_nome ON marca (LOWER(TRIM(nome)));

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

CREATE UNIQUE INDEX IF NOT EXISTS ux_veiculo_placa ON veiculo (UPPER(TRIM(placa)));

-- Sem chave estrangeira para preservar o histórico após a exclusão do veículo.
CREATE TABLE IF NOT EXISTS log_transacao (
    codigo SERIAL PRIMARY KEY,
    veiculo_codigo INTEGER NOT NULL,
    operacao VARCHAR(10) NOT NULL,
    data_hora TIMESTAMPTZ NOT NULL DEFAULT clock_timestamp(),
    CONSTRAINT ck_log_operacao CHECK (operacao IN ('INSERT', 'UPDATE', 'DELETE'))
);

-- Remova nas extremidades os mesmos espaços que o Trim do .NET reconhece.
-- O segundo argumento do btrim é um conjunto de caracteres, não uma expressão regular.
CREATE OR REPLACE FUNCTION aparar_espacos(text)
RETURNS text LANGUAGE sql IMMUTABLE STRICT AS $$
    SELECT btrim($1,
        E'\t\n\013\f\r \u0085\u00A0\u1680' ||
        E'\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A' ||
        E'\u2028\u2029\u202F\u205F\u3000');
$$;

CREATE OR REPLACE FUNCTION normalizar_nome_marca()
RETURNS TRIGGER AS $$
BEGIN
    NEW.nome := aparar_espacos(NEW.nome);
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER tg_normalizar_nome_marca
BEFORE INSERT OR UPDATE ON marca
FOR EACH ROW EXECUTE FUNCTION normalizar_nome_marca();

CREATE OR REPLACE FUNCTION validar_ano_veiculo()
RETURNS TRIGGER AS $$
BEGIN
    NEW.placa := upper(aparar_espacos(NEW.placa));
    NEW.modelo := aparar_espacos(NEW.modelo);

    IF NEW.ano > EXTRACT(YEAR FROM CURRENT_DATE) THEN
        RAISE EXCEPTION 'O ano do veículo não pode ser maior que o ano atual.'
            USING ERRCODE = '23514', CONSTRAINT = 'ck_veiculo_ano_maximo';
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER tg_validar_ano_veiculo
BEFORE INSERT OR UPDATE ON veiculo
FOR EACH ROW EXECUTE FUNCTION validar_ano_veiculo();

CREATE OR REPLACE FUNCTION registrar_log_veiculo()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO log_transacao (veiculo_codigo, operacao, data_hora)
    VALUES (CASE WHEN TG_OP = 'DELETE' THEN OLD.codigo ELSE NEW.codigo END,
            TG_OP, clock_timestamp());
    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE TRIGGER tg_log_veiculo
AFTER INSERT OR UPDATE OR DELETE ON veiculo
FOR EACH ROW EXECUTE FUNCTION registrar_log_veiculo();

COMMIT;
