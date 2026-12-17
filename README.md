# ETL com Registro de Carga, Conferencia e Aviso de Falha

Exemplo de portfolio de **Antonio Dhionatan Rodrigues Medeiros** — desenvolvedor de sistemas
(React, Angular, C#/.NET, PHP/Laravel), sustentacao e modernizacao de legados.

## O problema

Dado certo, na hora certa. Quando a carga atrasa ou vem incompleta, quem sente
nao e o sistema — e a pessoa que decide com numero velho sem saber que ele esta velho.
Relatorio bonito com dado errado e pior que relatorio nenhum: da confianca onde nao devia.

## O processo

ETL bom tem tres coisas:

1. **Registro de cada carga** — quantas linhas entraram, de onde, a que horas (`RegistroCarga`).
2. **Conferencia de totais** antes de liberar o dado (`Conferir`): esperado x carregado.
3. **Aviso quando algo nao rodou** — linha rejeitada gera aviso; falha gera alerta.
   Silencio nunca e uma opcao.

Linha invalida (quantidade zerada, valor quebrado) e rejeitada e contada,
nunca entra disfarcada de dado bom.

## Arquitetura e decisoes

- Pipeline isolado e testavel, sem dependencia de banco: origem e destino sao
  substituiveis (CSV hoje; tabela/API amanha) sem mudar a regra de conferencia.
- Historico de cargas em memoria neste exemplo; em producao, tabela de auditoria
  com o mesmo `RegistroCarga`.
- Aviso injetavel (`Action<string>`): console no exemplo; e-mail/WhatsApp em producao.

## Como rodar

```bash
dotnet run --project src/EtlConferencia
dotnet run --project tests   # registro, rejeicao, conferencia e alerta de falha
```
