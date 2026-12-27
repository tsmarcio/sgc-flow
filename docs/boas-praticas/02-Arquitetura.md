# Arquitetura — SGC Flow

## Visão simples

O repositório reúne **três partes independentes**, que estudam o mesmo tema (clientes e contratos) por ângulos diferentes. Elas não se falam entre si — e isso é declarado, não escondido.

```text
sgc-flow/
├── docs/index.html        → demonstração web (HTML/CSS/JS, dados fictícios)
├── src/Aulas.Console/     → console C#/.NET (CRUD + JSON local)
└── sql/                   → exercícios T-SQL (SQL Server)
```

## Demonstração web

- Um arquivo HTML com CSS e JavaScript, publicado no GitHub Pages: https://tsmarcio.github.io/sgc-flow/
- Dados fictícios embutidos, com data de referência 27/12/2026.
- O que a pessoa altera fica salvo no armazenamento local do navegador (localStorage) — ou seja, só naquele navegador e aparelho.
- Sem autenticação e sem servidor: é protótipo demonstrativo.

## Console C#

- C#/.NET (SDK do .NET 10), organizado por responsabilidade:
  - `Program.cs` — menu e interação no terminal.
  - `Modelos.cs` — entidades (cliente, funcionário, contrato e estados).
  - `Servico.cs` — regras de negócio e validações.
  - `Repositorio.cs` — leitura e gravação dos dados.
  - `Autoteste.cs` — testes de regras e persistência.
- Persistência em arquivo JSON local (`dados/cadastros.json`), pensado para execução individual, sem acessos simultâneos.

## Exercícios SQL

- Scripts numerados em `sql/`, do laboratório opcional (`00`) às consultas de aula (`01` a `04`) e à validação (`05`).
- Rodam em SQL Server (SSMS ou VS Code), na base AdventureWorks OLTP ou na base fictícia `LaboratorioAulasSql`.
- As aulas fazem apenas consultas SELECT.

## Evolução planejada (não implementada)

Integração das partes via ASP.NET Core, banco de dados relacional, autenticação e notificações. Enquanto isso não existe, nenhuma parte deve ser tratada como sistema comercial em produção.

Detalhe complementar já existente no repositório: [Arquitetura e requisitos do SGC](../ARQUITETURA.md).
