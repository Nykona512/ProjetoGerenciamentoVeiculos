-- Teste inicial do banco do Gerenciador de Veiculos
-- Todos os dados criados neste arquivo serao desfeitos com "rollback".

BEGIN;

INSERT INTO marca (nome)
VALUES ('Marca Teste Projeto');

INSERT INTO veiculo (placa, modelo, ano, marca_codigo, tipo)
VALUES (
    'TST1A23',
    'Modelo Teste',
    2020,
    (SELECT codigo FROM marca WHERE nome = 'Marca Teste Projeto'),
    'CARRO'
);

UPDATE veiculo
SET modelo = 'Modelo Atualizado'
WHERE placa = 'TST1A23';

DELETE FROM veiculo
WHERE placa = 'TST1A23';

-- Deve exibir insert, update e delete do mesmo veiculo:
SELECT veiculo_codigo, operacao, data_hora
FROM log_transacao
ORDER BY codigo;

-- Reverte os testes, inclusive os registros do log.
ROLLBACK;
