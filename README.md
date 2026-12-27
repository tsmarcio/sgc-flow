# SGC Flow — Sistema de Gerenciamento de Clientes e Contratos

**Uma visão centralizada da carteira de clientes, contratos e responsabilidades.**

O SGC Flow é uma reconstrução acadêmica de um sistema de gerenciamento de contratos (SGC), concebido para apoiar empresas de serviços no acompanhamento administrativo da carteira, identificar vencimentos, organizar responsáveis e consultar informações gerenciais.

## Demonstração interativa

[**Abrir demonstração online**](https://tsmarcio.github.io/sgc-flow/) · [Arquivo HTML](docs/index.html) · [Código C#](src/Aulas.Console) · [Exercícios SQL](sql)

Para executar a demonstração localmente, clone o repositório e abra `docs/index.html` em um navegador. Também é possível publicar essa pasta no GitHub Pages.

A interface é um **protótipo web demonstrativo** em HTML, CSS e JavaScript; utiliza dados inteiramente fictícios, data de referência 27/12/2026 e armazenamento local do navegador. Não está integrada ao console C# ou ao SQL Server e não inclui autenticação nem um backend de produção.


## Prévia das telas

**Dashboard gerencial** — indicadores, gráficos e contratos recentes.

[![Dashboard gerencial](docs/screenshots/dashboard.jpg)](https://tsmarcio.github.io/sgc-flow/)

| Gestão de contratos | Gestão de clientes |
|:---:|:---:|
| ![Contratos](docs/screenshots/contratos.jpg) | ![Clientes](docs/screenshots/clientes.jpg) |
| **Equipe e responsáveis** | **Relatórios e vencimentos** |
| ![Equipe](docs/screenshots/equipe.jpg) | ![Relatórios](docs/screenshots/relatorios.jpg) |

### O problema que a solução propõe resolver

- Informação sobre clientes e contratos dispersa em documentos ou planilhas.
- Dificuldade de identificar vencimentos e responsáveis.
- Ausência de uma visão gerencial consolidada da carteira.

### O que a demonstração apresenta

| Tela | Objetivo |
|---|---|
| Visão geral | Indicadores de contratos ativos, valor contratual, clientes e vencimentos, com gráficos |
| Contratos | Busca, filtros por situação, detalhes, minutas, fechamento, cancelamento e notas |
| Clientes | Cadastro, edição, exclusão protegida por vínculos e classificação de potenciais |
| Equipe | Gestão de responsáveis e contagem de contratos por funcionário |
| Relatórios | Carteira por gerente, vencimentos e exportação CSV |

**Arquitetura do laboratório:** console C#/.NET com modelos, serviços e persistência JSON; scripts de consultas SQL Server independentes; demonstração web local. Integração via ASP.NET Core, banco relacional, autenticação e notificações são evoluções planejadas, não funcionalidades comerciais concluídas.

## Sobre o projeto acadêmico

Projeto acadêmico reconstruído a partir de anotações, exercícios e capturas das aulas fornecidas.
Reúne consultas T-SQL, CRUD em C# com persistência JSON e um protótipo de Sistema de Gerenciamento de Contratos (SGC).

## Estrutura

```text
sgc-flow/
├── README.md
├── .gitignore
├── src/Aulas.Console/
│   ├── Aulas.Console.csproj
│   ├── Program.cs
│   ├── Modelos.cs
│   ├── Servico.cs
│   ├── Repositorio.cs
│   └── Autoteste.cs
├── sql/
│   ├── 00_laboratorio_opcional.sql
│   ├── 01_select_distinct.sql
│   ├── 02_where.sql
│   ├── 03_count_aggregations.sql
│   ├── 04_order_top.sql
│   └── 05_validar_laboratorio.sql
└── docs/
    ├── index.html
    ├── screenshots/
    ├── ARQUITETURA.md
    ├── ROTEIRO_ESTUDOS.md
    └── boas-praticas/   (9 documentos)
```

## Executando o C#

Pré-requisito: SDK do .NET 10. No terminal, na raiz do repositório:

```bash
dotnet --version
dotnet build src/Aulas.Console/Aulas.Console.csproj
dotnet run --project src/Aulas.Console/Aulas.Console.csproj
```

Digite a opção desejada no menu. Comece cadastrando um cliente e um funcionário (para ser associado como gerente); depois crie uma minuta de contrato.

Os dados ficam em `dados/cadastros.json` e as exportações em `dados/`.
A pasta é ignorada pelo Git. Use apenas informações fictícias. O console tem persistência local para execução individual, sem suporte a acessos concorrentes.

Para ver os testes de regras e persistência:

```bash
dotnet run --project src/Aulas.Console/Aulas.Console.csproj -- --self-test
```

## Executando o SQL Server

1. Conecte-se a uma instância de SQL Server pelo SQL Server Management Studio (SSMS) ou VS Code.
2. Se você tiver **AdventureWorks OLTP**, selecione essa base e execute os arquivos 01 a 04.
3. Caso contrário, execute **00_laboratorio_opcional.sql** para criar a base `LaboratorioAulasSql`, com schemas e dados de demonstração. É necessário ter permissão para criar banco.
4. Selecione a base correta em cada nova janela de consulta. Execute as aulas 01 a 04 individualmente.
5. Na base sintética inicial, execute **05_validar_laboratorio.sql** para conferir os resultados esperados. Não rode esse arquivo no AdventureWorks.

Os arquivos das aulas fazem apenas consultas SELECT. O arquivo opcional de instalação não modifica AdventureWorks e não sobrescreve tabelas existentes.

### Resultados esperados apenas no laboratório fictício inicial

| Consulta | Resultado esperado |
|---|---:|
| Produtos cadastrados | 6 |
| Produtos com tamanho | 4 |
| Tamanhos distintos | 3 |
| Produtos com peso bruto > 500 e <= 700 | 3 |
| Produtos com peso convertido > 500 kg e <= 700 kg | 1 |
| Empregados casados e assalariados | 1 |
| Produtos com IDs 1 a 4 | 4 |

A busca de Peter Krebs retorna um endereço fictício do domínio `example.test`. Os resultados no AdventureWorks dependem da edição e dos dados instalados.

## Competências praticadas

- T-SQL: SELECT, DISTINCT, WHERE, operadores, JOIN, COUNT, agregações, GROUP BY, ORDER BY e TOP.
- C#: classes, propriedades, encapsulamento, listas, LINQ, CRUD, JSON, validação e exceções.
- Modelagem: entidades, relacionamentos, estados de contrato e separação de responsabilidades.
- Rotina de desenvolvimento: testes, documentação, organização de versionamento e manuseio de dados fictícios.

## Documentação

- [Roteiro de estudos e correções](docs/ROTEIRO_ESTUDOS.md)
- [Arquitetura e requisitos do SGC](docs/ARQUITETURA.md)

### Documentação de boas práticas

Os 9 documentos do projeto, em ordem: [README](docs/boas-praticas/00-README.md) · [Requisitos](docs/boas-praticas/01-Requisitos.md) · [Arquitetura](docs/boas-praticas/02-Arquitetura.md) · [Instalação e Configuração](docs/boas-praticas/03-Instalacao-e-Configuracao.md) · [Manual do Usuário](docs/boas-praticas/04-Manual-do-Usuario.md) · [Testes e Qualidade](docs/boas-praticas/05-Testes-e-Qualidade.md) · [Segurança e Privacidade](docs/boas-praticas/06-Seguranca-e-Privacidade.md) · [Changelog](docs/boas-praticas/07-Changelog.md) · [Operação e Suporte](docs/boas-praticas/08-Operacao-e-Suporte.md)

## Verificação e limites

O projeto foi reconstruído pedagogicamente, e não é uma cópia integral do código de aula.
Os testes estão incluídos para execução local. A compilação .NET e execução T-SQL não foram realizadas no ambiente de montagem, que não dispõe do SDK .NET ou do SQL Server. 
O módulo SQL é independente do console. A autenticação, permissões reais, envio de notificações, agendamento automático e processamento de pagamentos não fazem parte desta implementação.

## Acesso ao código

```bash
git clone https://github.com/tsmarcio/sgc-flow.git
```

Projeto acadêmico e de portfólio. Dados fictícios, sem propósito de uso comercial em produção.

