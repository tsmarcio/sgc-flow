# Roteiro de aulas

## SQL Server

| Aula | Conceito | Arquivo |
|---|---|---|
| 1 | SELECT, projeção de colunas | 01_select_distinct.sql |
| 2 | DISTINCT, nomes únicos | 01_select_distinct.sql |
| 3 | WHERE e operadores de comparação | 02_where.sql |
| 4 | AND, OR, filtros combinados, JOIN | 02_where.sql |
| 5 | COUNT, MIN, MAX, SUM, AVG, GROUP BY | 03_count_aggregations.sql |
| 6 | ORDER BY, ASC, DESC, TOP | 04_order_top.sql |

Operadores: `=` igual, `>` maior, `<` menor, `>=` maior ou igual,
`<=` menor ou igual, `<>` diferente, `AND` todas as condições, `OR` pelo menos uma.
Para valores ausentes, utilize `IS NULL` e `IS NOT NULL`; comparações comuns não incluem NULL.

## C# e .NET

1. Execute o console e cadastre um cliente.
2. Localize o modelo Cliente e observe a propriedade Nome com getter/setter.
3. Cadastre um funcionário e exporte a lista JSON.
4. Leia o repositório e compare o código com a lógica de StreamWriter da aula.
5. Edite e remova um cliente sem contratos.
6. Crie uma minuta, finalize com o ID correto do gerente e tente editá-la.
7. Inclua uma nota com lembrete e consulte por gerente.
8. Execute o autoteste e analise cada cenário.

## Ferramentas e conceitos

- Visual Studio ou Visual Studio Code: edição, depuração e execução.
- .NET SDK: compilação e runtime do projeto.
- SQL Server e SSMS, ou extensão SQL Server para VS Code: consultas T-SQL.
- NuGet: gerenciamento de bibliotecas; este projeto não depende de pacotes externos.
- LINQ: consultas sobre coleções C#, utilizadas nos serviços.
- ASP.NET Core: evolução para aplicação web.
- Entity Framework Core: evolução para persistência relacional.
- SOLID, Clean Code, DDD e Clean Architecture: estudar após os fundamentos, distinguindo princípios de práticas arquiteturais.

## Correções aplicadas às anotações originais

- `FistName` → `FirstName`; `WHARE` → `WHERE`; `Winght` → `Weight`.
- Comparações com peso usam `> 500 AND Weight <= 700`.
- `COUNT(*)` conta linhas; `COUNT(Size)` conta valores não nulos;
  `COUNT(DISTINCT Size)` conta valores distintos não nulos.
- `TOP (4)` sozinho não garante IDs entre 1 e 4; use também `BETWEEN`.
- A busca de Peter Krebs usa JOIN por BusinessEntityID e não pressupõe um ID fixo.
- O getter de Nome retorna o campo de nome, não o campo de e-mail.
- Gravar múltiplos objetos consecutivos em um único arquivo não forma JSON válido; a persistência grava um documento único.
