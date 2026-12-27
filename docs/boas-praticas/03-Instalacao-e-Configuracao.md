# Instalação e Configuração — SGC Flow

São três partes independentes; instale só a que quiser usar.

## 1. Demonstração web (mais fácil)

- **Online:** abra https://tsmarcio.github.io/sgc-flow/ — não precisa instalar nada.
- **Local:** clone o repositório e abra `docs/index.html` no navegador.

```bash
git clone https://github.com/tsmarcio/sgc-flow.git
```

Os dados são fictícios e as alterações ficam salvas só no seu navegador.

## 2. Console C#

Pré-requisito: **SDK do .NET 10** instalado.

Na raiz do repositório:

```bash
dotnet --version
dotnet build src/Aulas.Console/Aulas.Console.csproj
dotnet run --project src/Aulas.Console/Aulas.Console.csproj
```

- Comece cadastrando um cliente e um funcionário (para ser o gerente); depois crie uma minuta de contrato.
- Os dados ficam em `dados/cadastros.json` e as exportações em `dados/`. Essa pasta é ignorada pelo Git.
- Use **apenas informações fictícias**.
- Para rodar os testes: `dotnet run --project src/Aulas.Console/Aulas.Console.csproj -- --self-test`

## 3. Exercícios SQL Server

1. Conecte-se a uma instância de SQL Server pelo SSMS ou pelo VS Code.
2. Se tiver a base **AdventureWorks OLTP**, selecione-a e execute os arquivos `01` a `04` da pasta `sql/`.
3. Se não tiver, execute `00_laboratorio_opcional.sql` para criar a base fictícia `LaboratorioAulasSql` (precisa de permissão para criar banco).
4. Em cada nova janela de consulta, confira se a base correta está selecionada.
5. Na base fictícia inicial, execute `05_validar_laboratorio.sql` para conferir os resultados esperados. **Não rode esse arquivo no AdventureWorks.**

Cuidados: os arquivos de aula fazem apenas SELECT. O laboratório opcional não modifica o AdventureWorks e não sobrescreve tabelas existentes.

## Configuração

Não há arquivo de configuração, chave ou senha para preencher: é projeto acadêmico local, sem serviço externo ligado.
