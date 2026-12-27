# Testes e Qualidade — SGC Flow

## O que existe de teste

### Autoteste do console C#
O console traz testes de regras e de persistência, executáveis localmente:

```bash
dotnet run --project src/Aulas.Console/Aulas.Console.csproj -- --self-test
```

Ele confere as regras principais do CRUD e a gravação/leitura do arquivo JSON.

### Validação do laboratório SQL
Na base fictícia `LaboratorioAulasSql`, o arquivo `sql/05_validar_laboratorio.sql` confere os resultados esperados das consultas. Na base inicial, o esperado é:

| Consulta | Resultado esperado |
|---|---:|
| Produtos cadastrados | 6 |
| Produtos com tamanho | 4 |
| Tamanhos distintos | 3 |
| Produtos com peso bruto > 500 e <= 700 | 3 |
| Produtos com peso convertido > 500 kg e <= 700 kg | 1 |
| Empregados casados e assalariados | 1 |
| Produtos com IDs 1 a 4 | 4 |

A busca de Peter Krebs retorna um endereço fictício do domínio `example.test`. No AdventureWorks, os resultados dependem da edição e dos dados instalados — por isso o arquivo de validação **não** deve rodar lá.

### Conferência manual da demonstração web
Roteiro rápido de conferência: abrir a demonstração, passar pelas telas de visão geral, contratos, clientes, equipe e relatórios; testar busca e filtro de contratos; cadastrar e editar um cliente fictício; tentar excluir cliente com contrato ligado (deve ser protegido); exportar o CSV de relatórios.

## Limites declarados

- A compilação .NET e a execução T-SQL não foram realizadas no ambiente de montagem do projeto, que não dispõe do SDK .NET nem do SQL Server. Os testes estão incluídos para execução local de quem clonar.
- Não há suíte automatizada da interface web: a conferência dela é manual, pelo roteiro acima.
- O projeto foi reconstruído pedagogicamente a partir de anotações, exercícios e capturas de aula — não é cópia integral do código de aula.

## Qualidade do código

Separação de responsabilidades no console (modelos, serviço, repositório), validações de regra, uso de LINQ e exceções tratadas, e dados sempre fictícios nos exemplos.
