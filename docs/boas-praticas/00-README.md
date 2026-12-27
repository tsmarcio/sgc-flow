# SGC Flow — documentação de boas práticas

## O que é

O **SGC Flow — Sistema de Gerenciamento de Clientes e Contratos** é uma reconstrução acadêmica de um sistema de gerenciamento de contratos (SGC). A ideia é simples: reunir numa visão só a carteira de clientes e contratos de uma empresa de serviços, para enxergar vencimentos, responsáveis e números gerenciais sem depender de planilha solta.

## Para que serve

- Acompanhar a carteira de clientes e contratos de forma centralizada.
- Identificar contratos perto do vencimento.
- Organizar quem é responsável por cada contrato.
- Consultar indicadores e relatórios gerenciais.

## O que tem no repositório

| Parte | O que é |
|---|---|
| Demonstração web (`docs/index.html`) | Protótipo em HTML, CSS e JavaScript, com dados fictícios e salvamento no navegador. No ar em https://tsmarcio.github.io/sgc-flow/ |
| Console C# (`src/Aulas.Console`) | CRUD em C#/.NET com modelos, serviços e persistência em arquivo JSON local. |
| Exercícios SQL (`sql/`) | Consultas T-SQL de aula (SELECT, WHERE, JOIN, agregações, ORDER BY, TOP), independentes do console. |

## Limites, sem maquiagem

É projeto acadêmico e de portfólio. A demonstração usa **dados inteiramente fictícios** (data de referência 27/12/2026), não tem login, não tem servidor de produção e não está integrada ao console C# nem ao SQL Server. Integração via ASP.NET Core, banco relacional, autenticação e notificações são evoluções planejadas, não funcionalidades prontas.

## Como esta documentação está organizada

1. [Requisitos](01-Requisitos.md) — o que o sistema precisa fazer.
2. [Arquitetura](02-Arquitetura.md) — como foi construído.
3. [Instalação e Configuração](03-Instalacao-e-Configuracao.md) — como colocar para rodar.
4. [Manual do Usuário](04-Manual-do-Usuario.md) — como usar no dia a dia.
5. [Testes e Qualidade](05-Testes-e-Qualidade.md) — o que foi testado e como conferir.
6. [Segurança e Privacidade](06-Seguranca-e-Privacidade.md) — dados, cuidados e limites.
7. [Changelog](07-Changelog.md) — histórico do que mudou.
8. [Operação e Suporte](08-Operacao-e-Suporte.md) — como manter e resolver problema.

Documentos que já existiam no repositório e continuam valendo: [Arquitetura e requisitos do SGC](../ARQUITETURA.md) e [Roteiro de estudos e correções](../ROTEIRO_ESTUDOS.md).
