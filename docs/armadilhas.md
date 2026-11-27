# Armadilhas que já resolvi

Problemas reais de FV, descritos de forma genérica.

## Null reference por filtro nomeado

**Sintoma:** a FV funciona para alguns usuários e quebra com erro de referência nula para outros.

**Causa:** a atividade usava um filtro nomeado salvo, e filtros nomeados podem estar ligados ao perfil de quem criou.

**Solução:** trocar o filtro nomeado por um filtro SQL direto na chave primária do registro.

## Sentença recusada na validação

**Sintoma:** a consulta roda no SQL Server, mas o RM não aceita salvar a sentença.

**Causa:** a consulta usava tabela temporária ou mais de um comando.

**Solução:** reescrever como um único `SELECT`, usando CTE ou subconsulta no lugar da tabela temporária.

## FV não salva por conflito de plugin

**Sintoma:** ao salvar a FV aparece um erro que não tem relação com o fluxo.

**Causa:** um plugin customizado instalado no ambiente interceptava o salvamento.

**Solução:** identificar o plugin pelo log, avaliar com o responsável e ajustar ou desativar no ambiente afetado.

## Erro com `WITH (NOLOCK)`

**Sintoma:** erro de sintaxe numa consulta que funciona no SSMS.

**Solução:** usar `(NOLOCK)` sem a palavra `WITH`.
