# Atividades mais usadas

Resumo prático das atividades que aparecem nos padrões deste repositório.

| Atividade | Para que serve | Quando usar |
|---|---|---|
| **Consulta SQL** | Executa uma sentença e devolve o resultado para o fluxo | Ler dados para validar ou decidir |
| **Decisão (If/Else)** | Segue um caminho ou outro conforme uma condição | Validações, regras por tipo |
| **Gerar exceção** | Interrompe a operação e mostra uma mensagem ao usuário | Bloquear um salvamento inválido |
| **Coleção** | Guarda várias linhas de uma consulta para percorrer depois | Inclusões em lote, digitação e aplicação |
| **ForEach** | Percorre cada item de uma coleção | Aplicar a mesma ação em várias linhas |
| **Código (C#)** | Executa lógica em C# dentro da FV | Quando a atividade pronta não resolve |
| **Executar procedure** | Chama uma stored procedure do banco | Processos pesados que já existem no banco |
| **Enviar e-mail** | Dispara uma mensagem com dados do fluxo | Alertas e monitoramentos |

## Dicas gerais

- Prefira validar com **Consulta SQL + Decisão** antes de partir para código C#. Fica mais fácil de manter.
- A mensagem da **Gerar exceção** deve dizer o que está errado e o que o usuário precisa fazer.
- Use parâmetros tipados (`:CAMPO_N` para número, `:CAMPO_S` para texto) para ligar a sentença ao registro em uso.
- Mantenha cada FV com um objetivo só. Se o fluxo crescer demais, divida.
