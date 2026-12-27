# Manual do Usuário — SGC Flow

Este manual cobre a demonstração web, que é a parte feita para clicar e usar. Lembrete importante: **todos os dados são fictícios** e o que você alterar fica salvo só no seu navegador.

## Abrindo

Acesse https://tsmarcio.github.io/sgc-flow/ ou abra `docs/index.html` localmente. Não pede login.

## Visão geral

A primeira tela mostra o resumo da carteira: contratos ativos, valor contratual, clientes e vencimentos, com gráficos e a lista de contratos recentes. É a tela para responder “como estamos?” em poucos segundos.

## Contratos

- Use a **busca** para achar um contrato e os **filtros por situação** para separar, por exemplo, o que está ativo do que já fechou.
- Abra um contrato para ver os **detalhes**.
- Trabalhe com **minutas**, faça o **fechamento** ou o **cancelamento** quando for o caso.
- Registre **notas** para deixar o histórico do que foi combinado.

## Clientes

- **Cadastre** um cliente novo e **edite** os dados quando mudarem.
- A **exclusão é protegida**: se o cliente tiver contratos ligados, o sistema não apaga de qualquer jeito — é para não perder o vínculo.
- Use a **classificação de potenciais** para separar quem ainda é oportunidade de quem já é cliente.

## Equipe

- Gerencie os **responsáveis** (gerentes/funcionários).
- Veja **quantos contratos estão com cada um**, para equilibrar a carga de trabalho.

## Relatórios

- **Carteira por gerente:** o que cada responsável tem na mão.
- **Vencimentos:** o que está para vencer, para agir antes.
- **Exportação CSV:** baixa a lista para abrir em planilha.

## Console C# (uso rápido)

Rode o console (veja [Instalação e Configuração](03-Instalacao-e-Configuracao.md)), escolha a opção no menu e siga a ordem: primeiro cliente e funcionário, depois a minuta de contrato. Use só dados fictícios.

## Se algo parecer estranho

Como os dados ficam no navegador, outro aparelho ou navegador mostra a demonstração do zero. Isso é esperado neste protótipo — não é perda de dados reais, porque não há dados reais aqui.
