# Laboratório de C# e SQL Server

Projeto acadêmico reconstruído a partir de anotações, exercícios e capturas das aulas fornecidas.
Reúne consultas T-SQL, CRUD em C# com persistência JSON e um protótipo de Sistema de Gerenciamento de Contratos (SGC).

## Estrutura

```text
Projeto_Aulas_CSharp_SQLServer/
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
    ├── ARQUITETURA.md
    └── ROTEIRO_ESTUDOS.md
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

## Verificação e limites

O projeto foi reconstruído pedagogicamente, e não é uma cópia integral do código de aula.
Os testes estão incluídos para execução local. A compilação .NET e execução T-SQL não foram realizadas no ambiente de montagem, que não dispõe do SDK .NET ou do SQL Server. 
O módulo SQL é independente do console. A autenticação, permissões reais, envio de notificações, agendamento automático e processamento de pagamentos não fazem parte desta implementação.

## GitHub

Extraia esta pasta, abra-a no Visual Studio Code e crie um repositório próprio.
O projeto está preparado para versionamento; nenhuma contribuição histórica nem publicação em repositórios existentes é criada por este pacote.
