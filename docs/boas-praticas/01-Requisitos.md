# Requisitos — SGC Flow

## O problema

Numa empresa de serviços, a informação de clientes e contratos costuma ficar espalhada em documentos e planilhas. Com isso, fica difícil saber o que está vencendo, quem responde por cada contrato e como está a carteira como um todo.

## O que o sistema precisa fazer

### Visão geral (dashboard)
- Mostrar indicadores de contratos ativos, valor contratual, clientes e vencimentos.
- Apresentar gráficos de leitura rápida e os contratos recentes.

### Contratos
- Buscar contratos e filtrar por situação.
- Ver detalhes, trabalhar com minutas, fechar e cancelar contratos.
- Registrar notas no contrato.

### Clientes
- Cadastrar, editar e excluir clientes.
- Proteger a exclusão quando o cliente tem vínculos (contratos ligados a ele).
- Classificar clientes potenciais.

### Equipe e responsáveis
- Gerenciar os responsáveis (funcionários/gerentes).
- Contar quantos contratos estão com cada responsável.

### Relatórios
- Carteira por gerente.
- Lista de vencimentos.
- Exportação em CSV.

### Console C# (laboratório)
- CRUD de clientes, funcionários e contratos pelo menu do console.
- Persistência local em arquivo JSON (`dados/cadastros.json`), com exportações em `dados/`.
- Validações de regra e autoteste executável (`--self-test`).

### Exercícios SQL (laboratório)
- Consultas T-SQL de estudo: SELECT, DISTINCT, WHERE, operadores, JOIN, COUNT, agregações, GROUP BY, ORDER BY e TOP.
- Laboratório opcional com dados fictícios para quem não tem a base AdventureWorks.

## O que não faz parte (ainda)

- Login e permissões reais de usuário.
- Servidor de produção (backend) e banco relacional integrado.
- Envio de notificações e agendamento automático.
- Processamento de pagamentos.
- Uso com dados reais de clientes: a demonstração trabalha só com dados fictícios.

Esses itens são evoluções planejadas, registradas como tal para não prometer o que não existe.
