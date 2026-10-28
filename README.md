# Projeto Gerenciamento de Veículos

Aplicação desktop para Windows, desenvolvida em **C# com Windows Forms e .NET 10**, para cadastrar e gerenciar marcas e veículos. Os dados são persistidos no **PostgreSQL**, executado pelo **Docker**.

## Funcionalidades

- **Marcas:** cadastrar, listar, alterar e excluir.
- **Veículos:** cadastrar, listar, alterar e excluir carros e motos.
- **Orientação a objetos:** classe abstrata `Veiculo` e classes derivadas `Carro` e `Moto`.
- **Validações:** nome de marca obrigatório e único; placa obrigatória e única; modelo obrigatório; ano entre 1950 e o atual; marca válida; proibição de excluir marca com veículo vinculado.
- **Auditoria:** trigger no PostgreSQL registra `INSERT`, `UPDATE` e `DELETE` de veículos em `log_transacao`.
- **Erros:** mensagens amigáveis nos formulários e registro de exceções em arquivo local.
- **Testes:** projeto MSTest com cenários de placa vazia e ano inválido.

## Tecnologias

- Visual Studio Community 2026 / .NET 10 / Windows Forms
- C#
- PostgreSQL com Docker Compose
- Npgsql para acesso ao PostgreSQL
- MSTest para testes unitários

## Organização do código

```text
ProjetoGerenciamentoVeiculos/         (pasta da solução)
├── ProjetoGerenciamentoVeiculos/    (aplicação Windows Forms)
│   ├── Data/                        (conexão com o banco)
│   ├── Database/                    (scripts SQL)
│   ├── Forms/                       (janelas da aplicação)
│   ├── Models/                      (Marca, Veiculo, Carro e Moto)
│   ├── Repositories/                (operações SQL)
│   ├── Services/                    (regras e validações)
│   ├── Utils/                       (Logger e tratamento de erros)
│   ├── Program.cs
│   ├── ProjetoGerenciamentoVeiculos.csproj
│   └── docker-compose.yml
└── ProjetoGerenciamentoVeiculos.Tests/ (testes MSTest)
```

> A estrutura acima considera a organização mostrada no Visual Studio durante o desenvolvimento. Confira os caminhos da sua solução antes de publicar.

## Como executar no Windows

### Pré-requisitos

1. Windows 10/11 compatível com .NET 10.
2. **Visual Studio Community 2026**, com suporte a desenvolvimento desktop .NET, **ou** SDK do .NET 10 para executar pelo terminal.
3. **Docker Desktop** com motor Docker iniciado.
4. Conexão à internet na primeira restauração dos pacotes NuGet.

### 1. Iniciar o PostgreSQL

No terminal, entre na pasta do **projeto de aplicação** (a que contém `docker-compose.yml`) e execute:

```powershell
docker compose up -d
docker compose ps
```

A configuração de desenvolvimento criada no projeto utiliza PostgreSQL na **porta 5438** do computador e banco `gerenciador_veiculos`.

### 2. Criar as tabelas e triggers

Se ainda não existirem, copie e execute o script de criação de banco:

```powershell
docker cp .\Database\01_criar_banco.sql gerenciador_veiculos_db:/tmp/01_criar_banco.sql
docker compose exec postgres psql -U veiculos -d gerenciador_veiculos -v ON_ERROR_STOP=1 -f /tmp/01_criar_banco.sql
```

**Execute a criação apenas na configuração apropriada do banco.** Se as tabelas já existem, não é necessário recriá-las. O script `02_testar_banco.sql` pode ser usado separadamente para verificar as restrições e a auditoria, de acordo com suas instruções.

### 3. Iniciar o programa

No Visual Studio, abra o arquivo da **solução** (`.sln` ou `.slnx`), selecione o projeto de aplicação como inicial e pressione **F5**.

Alternativamente, com o SDK .NET 10 instalado, a partir da pasta do projeto de aplicação:

```powershell
dotnet restore
dotnet run
```

O Windows Forms abre a janela principal, pela qual é possível acessar os cadastros de marcas e veículos.

### 4. Executar os testes

No Visual Studio: **Teste → Gerenciador de Testes → Executar Todos**.

Ou a partir da pasta da solução:

```powershell
dotnet test
```

Cenários dos testes unitários MSTest:

1. Cadastrar veículo sem placa deve lançar `ArgumentException`.
2. Cadastrar veículo com ano inferior a 1950 deve lançar `ArgumentException`.

As restrições implementadas **no PostgreSQL** também precisam ser verificadas pelo script SQL e pelos testes manuais da aplicação. Os testes unitários acima não substituem os testes do banco.

## Como usar

1. Abra **Gerenciar marcas** e cadastre uma marca (por exemplo, Toyota).
2. Abra **Gerenciar veículos** e selecione uma marca, tipo (carro ou moto), placa, modelo e ano.
3. Utilize a tabela para selecionar registros e os botões para alterar ou excluir.
4. Tente criar uma marca ou placa duplicada para conferir as mensagens amigáveis de validação.

## Auditoria e logs

A tabela `log_transacao` registra automaticamente operações de inclusão, alteração e exclusão na tabela `veiculo`. Para consultar:

```powershell
docker compose exec postgres psql -U veiculos -d gerenciador_veiculos -c "SELECT * FROM log_transacao ORDER BY codigo DESC LIMIT 20;"
```

O registro de **erros da aplicação** é separado e fica em:

```text
%LOCALAPPDATA%\ProjetoGerenciamentoVeiculos\Logs\erros.txt
```
