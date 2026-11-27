# Padrão de SQL

Regras usadas em todas as sentenças deste repositório.

- **Sem apelidos de tabela.** Sempre o nome completo (`SALUNO.RA`, não `A.RA`).
- **`(NOLOCK)` sem `WITH`** em tabelas físicas. O parser do RM às vezes interpreta mal `WITH (NOLOCK)` e gera erro.
- **Vírgula antes da coluna** nas listas, para facilitar comentar ou mover linhas.
- **`WHERE 1=1`** e cada filtro numa linha começando com `AND`.
- **`DECLARE` no topo** quando o mesmo parâmetro aparece mais de uma vez, para preencher num lugar só.
- **Comentários curtos**, sempre entre `/* */`, com no máximo duas linhas. Explicações maiores ficam no README do padrão.
- **Sentenças são um único `SELECT`**: o RM não aceita tabela temporária, `INSERT` ou `EXEC` numa consulta SQL.

## Exemplo

```sql
DECLARE @CODCOLIGADA INT = :CODCOLIGADA_N

SELECT
  SALUNO.RA
, PPESSOA.NOME
FROM SALUNO (NOLOCK)
INNER JOIN PPESSOA (NOLOCK)
  ON PPESSOA.CODIGO = SALUNO.CODPESSOA
WHERE 1=1
AND SALUNO.CODCOLIGADA = @CODCOLIGADA
```
