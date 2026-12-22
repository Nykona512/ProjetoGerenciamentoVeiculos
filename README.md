# Gerenciamento de veículos

Aplicação para Windows desenvolvida em C# com Windows Forms, .NET 10 e PostgreSQL 17. Permite cadastrar, listar, alterar e excluir marcas, carros e motos.

## Como executar

Use Windows, o SDK do .NET 10 e o Docker Desktop com contêineres Linux. Para desenvolver pelo Visual Studio 2026, instale a carga de trabalho **Desenvolvimento para desktop com .NET**. A primeira execução pode precisar de internet para restaurar os pacotes NuGet e baixar a imagem do PostgreSQL.

### 1. Iniciar o PostgreSQL

Com o Docker Desktop em execução, abra o PowerShell na pasta que contém `ProjetoGerenciamentoVeiculos.slnx`. O bloco abaixo cria um `.env` com senha aleatória somente se o arquivo ainda não existir.

```powershell
Push-Location .\ProjetoGerenciamentoVeiculos
if (-not (Test-Path .env)) {
    $senha = [guid]::NewGuid().ToString('N')
    (Get-Content .env.exemplo) -replace '^VEICULOS_DB_PASSWORD=$', "VEICULOS_DB_PASSWORD=$senha" |
        Set-Content .env -Encoding ascii
}
docker compose up -d --wait
docker compose ps
Pop-Location
```

O serviço `postgres` deve aparecer como `healthy`. No primeiro uso de um volume vazio, o Compose cria o banco `gerenciador_veiculos` e executa [01_criar_banco.sql](ProjetoGerenciamentoVeiculos/Database/01_criar_banco.sql) automaticamente.

- O exemplo usa `127.0.0.1:5438` e o usuário `veiculos`. Se a porta estiver ocupada, ajuste `VEICULOS_DB_PORT` no `.env` antes de iniciar.
- Se houver outra cópia deste projeto em uso, escolha também um nome exclusivo para o Compose, por exemplo `COMPOSE_PROJECT_NAME=veiculos_local`, para separar os volumes.
- O arquivo `.env` contém a senha local e fica fora do Git. As variáveis de ambiente do Windows têm prioridade. Reinicie a aplicação após alterar a configuração.
- Em volumes existentes, use as credenciais da primeira inicialização. Alterar a senha no arquivo não muda a senha já cadastrada no PostgreSQL.

Para usar um PostgreSQL 17 instalado sem Docker, crie um banco vazio, execute nele o script de criação e preencha as cinco variáveis de conexão do [arquivo de exemplo](ProjetoGerenciamentoVeiculos/.env.exemplo) em `ProjetoGerenciamentoVeiculos/.env`. Nesse caso, dispense os comandos do Docker.

### 2. Compilar e abrir a aplicação

No Visual Studio, abra [ProjetoGerenciamentoVeiculos.slnx](ProjetoGerenciamentoVeiculos.slnx), defina **ProjetoGerenciamentoVeiculos** como projeto de inicialização e pressione **F5**.

Pelo PowerShell, a partir da pasta da solução, use os comandos abaixo.

```powershell
dotnet restore
dotnet build -c Release --no-restore
dotnet run --project .\ProjetoGerenciamentoVeiculos -c Release --no-build
```

### 3. Usar os cadastros

1. Em **Gerenciar marcas**, informe um nome e clique em **Cadastrar**.
2. Feche a janela, abra **Gerenciar veículos** e preencha placa, modelo, ano, tipo e marca.
3. Selecione uma linha para **Alterar** ou **Excluir** o registro. A exclusão pede confirmação.
4. Use **Limpar** para sair da edição e iniciar outro cadastro. **Atualizar lista** busca os dados novamente e descarta alterações ainda não salvas.

Para parar o banco preservando os dados, execute `docker compose stop` na pasta `ProjetoGerenciamentoVeiculos`. Para iniciá-lo de novo, use `docker compose up -d --wait` na mesma pasta.

## Regras e organização

| Regra | Garantia no PostgreSQL |
| --- | --- |
| Nome da marca obrigatório e único | `NOT NULL`, `CHECK` e índice único sem diferenciar maiúsculas e minúsculas |
| Marca vinculada a um veículo não pode ser excluída | Chave estrangeira com `ON DELETE RESTRICT` |
| Placa obrigatória e única | Normalização, `NOT NULL`, `CHECK` e índice único |
| Modelo obrigatório | `NOT NULL` e `CHECK` para impedir texto em branco |
| Ano entre 1950 e o ano corrente, inclusive | `CHECK` para o mínimo e gatilho para o máximo em inserções e alterações |
| Todo veículo tem uma marca existente e um tipo válido | Chave estrangeira obrigatória e `CHECK` para `CARRO` ou `MOTO` |

A classe abstrata `Veiculo` contém código, placa, modelo, ano e marca. As classes `Carro` e `Moto` definem o tipo. Os modelos ficam em `Models`, os formulários em `Forms` e as validações da aplicação em `Services`. As consultas parametrizadas estão em `Repositories` e a configuração do Npgsql em `Data`.

## Testes

### Testes unitários

Execute `dotnet test -c Release` na pasta da solução ou use **Teste → Gerenciador de Testes → Executar Todos** no Visual Studio. Os testes unitários não precisam de um banco ativo.

- [VeiculoServiceTests](ProjetoGerenciamentoVeiculos.Tests/VeiculoServiceTests.cs) verifica placa vazia ou longa, modelo em branco, marca sem código, anos fora da faixa, os dois limites válidos e a criação de carros e motos.
- [MarcaServiceTests](ProjetoGerenciamentoVeiculos.Tests/MarcaServiceTests.cs) verifica nomes em branco e nomes com mais de 100 caracteres.

### Restrições e auditoria no PostgreSQL

O [teste SQL](ProjetoGerenciamentoVeiculos/Database/02_testar_banco.sql) verifica as restrições diretamente no banco e confere a ordem e a data das três operações no histórico. O script faz `ROLLBACK` dos registros, mas as sequências de códigos podem avançar. Use um banco de testes vazio.

Para testar com o usuário padrão, rode o bloco **na pasta da solução** com o contêiner em execução. Ele cria um banco separado com nome único.

```powershell
Push-Location .\ProjetoGerenciamentoVeiculos
$bancoTeste = "teste_" + [guid]::NewGuid().ToString('N')
docker compose exec -T postgres createdb -U veiculos $bancoTeste
docker compose cp ./Database/02_testar_banco.sql postgres:/tmp/02_testar_banco.sql
docker compose exec -T postgres psql -U veiculos -d $bancoTeste -v ON_ERROR_STOP=1 -f /docker-entrypoint-initdb.d/01_criar_banco.sql -f /tmp/02_testar_banco.sql
docker compose exec -T postgres dropdb -U veiculos $bancoTeste
Pop-Location
```

O resultado esperado inclui a mensagem `Validações e auditoria verificadas com sucesso.` seguida de `ROLLBACK`.

## Histórico e diagnóstico

Um gatilho registra cada `INSERT`, `UPDATE` e `DELETE` de veículo em `log_transacao`, com código do veículo, operação, data e hora. O histórico permanece disponível após a exclusão. Para consultar os registros recentes, execute na pasta do Compose usando a configuração padrão.

```powershell
docker compose exec -T postgres psql -U veiculos -d gerenciador_veiculos -c "SELECT * FROM log_transacao ORDER BY codigo DESC LIMIT 20;"
```

Em caso de erro, a interface mostra uma mensagem e a aplicação registra a exceção em `%LOCALAPPDATA%\ProjetoGerenciamentoVeiculos\Logs\erros.txt`. Se a conexão falhar, confira `docker compose ps`, a porta e as credenciais. Para aplicar os gatilhos atualizados a um banco da versão anterior, execute na pasta do Compose com o usuário e o banco correspondentes.

```powershell
docker compose exec -T postgres psql -U veiculos -d gerenciador_veiculos -v ON_ERROR_STOP=1 -f /docker-entrypoint-initdb.d/01_criar_banco.sql
```

## Publicação local para Windows x64

Com o banco configurado, execute na pasta da solução.

```powershell
dotnet publish .\ProjetoGerenciamentoVeiculos -c Release -p:PublishProfile=FolderProfile
```

A saída fica em `ProjetoGerenciamentoVeiculos\bin\Release\net10.0-windows\win-x64\publish`. Ao mover a aplicação, leve a pasta publicada inteira e configure um `.env` local ao lado do executável. A publicação inclui o runtime do .NET e requer acesso ao PostgreSQL.
