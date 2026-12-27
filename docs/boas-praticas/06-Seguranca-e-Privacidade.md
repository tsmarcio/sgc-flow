# Segurança e Privacidade — SGC Flow

## Regra principal

**Só dados fictícios.** A demonstração web, o console e o laboratório SQL foram feitos para estudo. Não cadastre cliente real, documento, telefone, e-mail verdadeiro ou qualquer dado pessoal aqui.

## Como os dados ficam guardados

- **Demonstração web:** alterações ficam no armazenamento local do seu navegador (localStorage). Nada é enviado para servidor, porque não há servidor.
- **Console C#:** dados em arquivo local `dados/cadastros.json`, dentro da sua máquina. A pasta `dados/` é ignorada pelo Git, para não subir cadastro por engano.
- **SQL:** o laboratório opcional cria uma base fictícia separada (`LaboratorioAulasSql`), não modifica o AdventureWorks e não sobrescreve tabelas existentes. As consultas de aula são somente SELECT.

## O que não existe (e por isso não protege nada)

- Não há login nem senha: quem abre a demonstração usa direto. Por isso ela não pode guardar informação de verdade.
- Não há permissões por usuário, criptografia de dados nem registro de auditoria.
- Não há envio de notificações, pagamento ou integração com sistema externo.

## Cuidados ao usar e ao compartilhar

- Ao tirar print ou gravar tela, confira se só aparecem dados fictícios.
- Ao clonar e adaptar, mantenha a pasta `dados/` fora do versionamento.
- Se um dia este protótipo virar sistema de verdade, o mínimo antes de qualquer dado real é: autenticação, permissões por perfil, banco de dados com backup, registro de acesso e adequação à LGPD. Nada disso está implementado hoje.

## Privacidade

Nenhum dado pessoal é coletado pelo projeto: sem cadastro de visitante, sem rastreador e sem serviço externo ligado à demonstração.
