# 02, Validação com regras por tipo (If encadeado)

## Objetivo e gatilho

Cada tipo de turma exige campos diferentes. Exemplo fictício:

| Tipo | Campo obrigatório |
|---|---|
| Presencial | Sala |
| EAD | Link do ambiente virtual |
| Híbrida | Sala e link |

**Gatilho:** antes de salvar a turma.

## Fluxo

```mermaid
flowchart TD
    A([Início]) --> B[Consulta SQL<br/>tipo e campos da turma]
    B --> C{Tipo = Presencial?}
    C -- Sim --> D{Sala vazia?}
    C -- Não --> E{Tipo = EAD?}
    E -- Sim --> F{Link vazio?}
    E -- Não --> G{Sala ou link vazio?}
    D -- Sim --> X[Gerar exceção]
    F -- Sim --> X
    G -- Sim --> X
    D -- Não --> OK([Salva])
    F -- Não --> OK
    G -- Não --> OK
```

## Atividades

| Atividade | Papel neste fluxo |
|---|---|
| Consulta SQL | Traz o tipo e os campos complementares ([sentenca.sql](sentenca.sql)) |
| Decisão (várias) | Uma por tipo, depois uma por campo |
| Gerar exceção | Mensagem específica para cada caso |

## Alternativa mais enxuta

Quando as regras crescem, vale mover a lógica para a sentença e devolver direto a mensagem de erro. Assim o fluxo fica com uma Decisão só: "a mensagem veio preenchida?". É o que a coluna `MENSAGEM` da sentença faz.

## Pontos de atenção

- Deixe as mensagens específicas ("Turma EAD precisa do link do ambiente virtual").
- Campos complementares ficam em tabela própria. Confira o nome real da coluna no seu ambiente.
