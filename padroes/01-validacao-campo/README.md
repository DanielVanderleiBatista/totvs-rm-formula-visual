# 01, Validação de campo por consulta

## Objetivo e gatilho

Impedir que um aluno seja salvo sem e-mail cadastrado.
**Gatilho:** antes de salvar o cadastro do aluno.

## Fluxo

```mermaid
flowchart LR
    A([Início]) --> B[Consulta SQL<br/>busca o e-mail da pessoa]
    B --> C{E-mail vazio?}
    C -- Sim --> D[Gerar exceção<br/>mensagem ao usuário]
    C -- Não --> E([Salva normalmente])
```

## Atividades

| Atividade | Papel neste fluxo |
|---|---|
| Consulta SQL | Lê o e-mail da pessoa ligada ao aluno ([sentenca.sql](sentenca.sql)) |
| Decisão | Verifica se o resultado veio vazio |
| Gerar exceção | Bloqueia o salvamento com a mensagem: "Informe o e-mail do aluno antes de salvar." |

## Pontos de atenção

- Trate `NULL` e texto em branco como vazio (a sentença já faz isso com `LTRIM`/`RTRIM`).
- A mensagem deve dizer o que fazer, não só o que está errado.
