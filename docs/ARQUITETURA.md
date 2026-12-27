# Arquitetura e modelagem — laboratório acadêmico

## Camadas

- **Apresentação:** `Program.cs`, menu de console e captura de dados.
- **Domínio:** `Modelos.cs`, entidades Cliente, Funcionario, Contrato, Equipamento e Nota.
- **Aplicação:** `Servico.cs`, regras de CRUD, vínculos e transições de estado.
- **Persistência:** `Repositorio.cs`, leitura/escrita JSON e exportação.
- **Verificação:** `Autoteste.cs`, cenários independentes sem dependência de banco.
- **SQL Server:** módulo de consultas independente; não é utilizado como armazenamento do console.

O projeto pratica separação de responsabilidades, encapsulamento, LINQ e persistência.
Não se trata de uma implementação completa de DDD/Clean Architecture.

## Modelo do SGC

```mermaid
erDiagram
    CLIENTE ||--o{ CONTRATO : possui
    FUNCIONARIO ||--o{ CONTRATO : gerencia
    CONTRATO ||--o{ EQUIPAMENTO : cobre
    CONTRATO ||--o{ NOTA : registra
```

```mermaid
stateDiagram-v2
    [*] --> Minuta
    Minuta --> Fechado : gerente vinculado
    Minuta --> Cancelado : motivo
    Fechado --> Cancelado : motivo
```

## Requisitos do trabalho e escopo da reconstrução

| Requisito | Situação no console |
|---|---|
| Cadastrar, buscar por documento, listar, editar clientes | Implementado |
| Clientes PF, PJ e potenciais | Implementado |
| Associar gerente e cliente ao contrato | Implementado |
| Projeto ou manutenção com equipamentos | Implementado |
| Editar somente minutas | Implementado |
| Fechar contrato pelo gerente associado | Regra simulada por ID, sem login |
| Cancelar com motivo | Implementado para gerente associado |
| Notas e lembretes | Consulta manual |
| Relatório por gerente e contratos vencidos | Consulta manual |
| Duas vias e carnê | Dois arquivos TXT e demonstrativo acadêmico de parcelas; sem boleto |
| Diretor com permissões de gerente | Modelado como requisito, não implementado |
| Relatório segunda-feira às 08h | Pendente de serviço de agendamento |
| Notificação automática de vencimento/lembrete | Pendente de serviço e canal de envio |
| Aprovação do diretor no fluxo alternativo | Pendente de regra de negócio e definição de papéis |

A duração e o valor total do contrato determinam o demonstrativo de parcelas mensais; o vencimento começa no mês seguinte à data de início. Essa convenção é uma simplificação didática, não uma regra financeira validada.

## Evolução: login e aplicação full stack

1. Migrar o console para ASP.NET Core (MVC, Razor Pages ou Web API).
2. Implementar ASP.NET Core Identity para autenticação e controle de sessão.
3. Armazenar senhas usando o mecanismo de hash do framework; nunca guardar senhas em texto puro.
4. Criar políticas de autorização para Auxiliar, Gerente e Diretor, validando acesso ao contrato por identidade.
5. Migrar a persistência JSON para SQL Server com Entity Framework Core, migrations e transações.
6. Criar telas responsivas HTML/CSS/JavaScript e validação no servidor.
7. Adicionar logs de auditoria sem dados sensíveis; HTTPS; proteção contra abusos; gerenciamento seguro de segredos.
8. Implementar serviço agendado com persistência do estado de execução e notificações autorizadas.
9. Cobrir regras com testes unitários, integração e testes de autorização.

Este laboratório não contém um login real, não protege dados em repouso e não deve receber informações pessoais reais.
