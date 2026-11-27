# 03, Digitação e aplicação

## Objetivo e gatilho

Permitir que o usuário preencha uma grade (por exemplo, um de-para de códigos) e aplicar o que foi digitado numa tabela, sem acesso direto ao banco.
**Gatilho:** execução manual da FV pelo usuário.

## Estrutura em 3 partes

1. **SQL de dados**: consulta na tabela de destino. As colunas retornadas viram campos editáveis na grade.
2. **Coleção**: liga as colunas da consulta e guarda as linhas digitadas.
3. **Atividade de código**: percorre a coleção e insere cada linha.

## Fluxo

```mermaid
flowchart LR
    A([Início]) --> B[SQL de dados<br/>monta a grade]
    B --> C[Usuário digita<br/>as linhas]
    C --> D[Coleção<br/>guarda as linhas]
    D --> E[Código C#<br/>percorre e insere]
    E --> F([Mensagem com o total aplicado])
```

## Atividades

| Atividade | Papel neste fluxo |
|---|---|
| Consulta SQL (dados) | Define as colunas da grade ([sentenca.sql](sentenca.sql)) |
| Coleção | Recebe as linhas preenchidas |
| Código | Valida cada linha e faz a inclusão ([exemplo-codigo.cs](exemplo-codigo.cs)) |

## Pontos de atenção

- Selecione **da própria tabela de destino**, para que os campos venham com o tipo certo e fiquem editáveis.
- Valide duplicidade antes de inserir.
- No fim, informe ao usuário quantas linhas foram aplicadas e quantas foram ignoradas.
