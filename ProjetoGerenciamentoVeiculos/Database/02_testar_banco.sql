-- Use um banco de testes. O rollback desfaz os dados e o log, mas não as sequências.
BEGIN;

-- Só passa se o comando falhar com o SQLSTATE esperado.
CREATE FUNCTION pg_temp.esperar_erro(comando text, estado text)
RETURNS void LANGUAGE plpgsql AS $$
BEGIN
    EXECUTE comando;
    RAISE EXCEPTION 'O banco aceitou uma operação inválida: %', comando;
EXCEPTION WHEN OTHERS THEN
    IF SQLSTATE <> estado THEN
        RAISE;
    END IF;
END;
$$;

DO $$
DECLARE
    id_marca int;
    id_veiculo int;
    ano_atual int := EXTRACT(YEAR FROM CURRENT_DATE);
    historico text[];
BEGIN
    INSERT INTO marca (nome) VALUES ('Marca de teste') RETURNING codigo INTO id_marca;
    INSERT INTO veiculo (placa, modelo, ano, marca_codigo, tipo)
        VALUES ('TST1A23', 'Modelo inicial', 1950, id_marca, 'CARRO')
        RETURNING codigo INTO id_veiculo;

    PERFORM pg_temp.esperar_erro('INSERT INTO marca (nome) VALUES (NULL)', '23502');
    PERFORM pg_temp.esperar_erro('INSERT INTO marca (nome) VALUES (''  '')', '23514');
    PERFORM pg_temp.esperar_erro('INSERT INTO marca (nome) VALUES ('' MARCA DE TESTE '')', '23505');
    PERFORM pg_temp.esperar_erro(format('DELETE FROM marca WHERE codigo = %s', id_marca), '23503');

    PERFORM pg_temp.esperar_erro(format(
        'INSERT INTO veiculo (placa, modelo, ano, marca_codigo, tipo)
         VALUES ('' tst1a23 '', ''Outro'', 2020, %s, ''MOTO'')', id_marca), '23505');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET placa = NULL WHERE codigo = %s', id_veiculo), '23502');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET placa = '' '' WHERE codigo = %s', id_veiculo), '23514');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET modelo = NULL WHERE codigo = %s', id_veiculo), '23502');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET modelo = chr(9) WHERE codigo = %s', id_veiculo), '23514');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET ano = NULL WHERE codigo = %s', id_veiculo), '23502');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET ano = 1949 WHERE codigo = %s', id_veiculo), '23514');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET ano = %s WHERE codigo = %s', ano_atual + 1, id_veiculo), '23514');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET marca_codigo = NULL WHERE codigo = %s', id_veiculo), '23502');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET marca_codigo = -1 WHERE codigo = %s', id_veiculo), '23503');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET tipo = ''OUTRO'' WHERE codigo = %s', id_veiculo), '23514');

    -- U+2003 é um espaço Unicode que pode vir de texto colado.
    PERFORM pg_temp.esperar_erro('INSERT INTO marca (nome) VALUES (chr(8195))', '23514');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET placa = chr(8195) WHERE codigo = %s', id_veiculo), '23514');
    PERFORM pg_temp.esperar_erro(format('UPDATE veiculo SET modelo = chr(8195) WHERE codigo = %s', id_veiculo), '23514');
    PERFORM pg_temp.esperar_erro('INSERT INTO marca (nome) VALUES (chr(8195) || ''Marca de teste'')', '23505');

    UPDATE marca SET nome = 'Marca alterada' WHERE codigo = id_marca;
    UPDATE veiculo SET modelo = 'Modelo atualizado', ano = ano_atual, tipo = 'MOTO'
        WHERE codigo = id_veiculo;
    DELETE FROM veiculo WHERE codigo = id_veiculo;
    DELETE FROM marca WHERE codigo = id_marca;

    SELECT array_agg(operacao::text ORDER BY codigo) INTO historico
    FROM log_transacao WHERE veiculo_codigo = id_veiculo AND data_hora IS NOT NULL;

    IF historico IS DISTINCT FROM ARRAY['INSERT', 'UPDATE', 'DELETE'] THEN
        RAISE EXCEPTION 'Histórico incorreto para o veículo %: %', id_veiculo, historico;
    END IF;
    RAISE NOTICE 'Validações e auditoria verificadas com sucesso.';
END;
$$;

ROLLBACK;
