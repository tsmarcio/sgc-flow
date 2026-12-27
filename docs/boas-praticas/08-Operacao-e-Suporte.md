# Operação e Suporte — SGC Flow

## Como manter funcionando

- **Demonstração web:** é arquivo estático publicado no GitHub Pages a partir da pasta `docs/`. Para atualizar, altera-se o `docs/index.html` no repositório e o Pages publica a nova versão. Não há servidor para reiniciar.
- **Console C#:** roda local, na máquina de quem clonou. Manutenção é recompilar com o SDK do .NET 10 e manter a pasta `dados/` com os cadastros fictícios.
- **SQL:** scripts de estudo executados manualmente no SQL Server; não há rotina agendada.

## Problemas comuns e o que fazer

| Sintoma | Causa provável | O que fazer |
|---|---|---|
| Demonstração abriu “do zero”, sem minhas alterações | Outro navegador/aparelho, ou limpeza de dados do navegador | Esperado: os dados ficam só naquele navegador. Recadastre os exemplos fictícios. |
| Console não compila | SDK do .NET 10 ausente ou versão diferente | Rode `dotnet --version`, instale o SDK do .NET 10 e repita o build. |
| Console não acha os dados | Pasta `dados/` apagada ou execução de outro diretório | Rode a partir da raiz do repositório; o arquivo `dados/cadastros.json` é recriado no uso. |
| Consulta SQL retorna erro ou vazio | Base errada selecionada na janela | Selecione AdventureWorks ou `LaboratorioAulasSql`, conforme o arquivo, e execute de novo. |
| Validação SQL não bate | Arquivo `05` rodado no AdventureWorks ou base já alterada | Rode a validação só na base fictícia inicial; se preciso, recrie o laboratório com o arquivo `00`. |
| Exclusão de cliente bloqueada | Cliente com contratos vinculados | É proteção de regra: trate os contratos antes de excluir. |

## Rotina recomendada de conferência

1. Abrir a demonstração e passar pelas cinco telas.
2. Rodar o autoteste do console (`--self-test`) após qualquer alteração no C#.
3. Na base fictícia, rodar a validação SQL após mexer nos scripts.

## Limites de suporte

É projeto acadêmico e de portfólio, sem atendimento comercial, sem SLA e sem dados reais envolvidos. Dúvida sobre o código se resolve pelo próprio repositório: README, [Arquitetura](../ARQUITETURA.md), [Roteiro de estudos](../ROTEIRO_ESTUDOS.md) e esta documentação de boas práticas.

## Antes de pensar em produção

Autenticação, permissões, banco relacional com backup, auditoria e LGPD são pré-requisitos — nenhum deles existe hoje. Veja [Segurança e Privacidade](06-Seguranca-e-Privacidade.md).
