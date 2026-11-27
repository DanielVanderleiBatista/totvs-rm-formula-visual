# totvs-rm-formula-visual

Padrões de **Fórmula Visual (FV)** do TOTVS RM, explicados com diagrama de fluxo, atividades usadas e sentenças SQL.

Todos os exemplos foram recriados do zero, com tabelas padrão do RM (documentadas publicamente no TDN) e dados fictícios. Nenhum fluxo, regra ou dado de cliente ou empregador está aqui.

## Padrões

| # | Padrão | Tipo | Resumo |
|---|---|---|---|
| 01 | [Validação de campo por consulta](padroes/01-validacao-campo/) | Leitura | Bloqueia o salvamento quando um campo obrigatório está vazio |
| 02 | [Validação com regras por tipo (If encadeado)](padroes/02-validacao-regras-por-tipo/) | Leitura | Regras diferentes conforme o tipo do registro |
| 03 | [Digitação e aplicação](padroes/03-digitacao-aplicacao/) | Inclusão | Grade editável, coleção e atividade de código que insere |
| 04 | Inclusão em lote | Inclusão | Em breve |
| 05 | Exclusão controlada | Exclusão | Em breve |
| 06 | Disparo de procedure | Execução | Em breve |
| 07 | Alerta por e-mail | Monitoramento | Em breve |

## Leitura de apoio

- [Atividades mais usadas](docs/atividades.md): o que cada atividade faz e quando usar.
- [Padrão de SQL](docs/padrao-sql.md): como as sentenças deste repositório são escritas.
- [Armadilhas que já resolvi](docs/armadilhas.md): erros comuns em FV e como contornar.

## Como ler cada padrão

Cada pasta em `padroes/` tem:

1. **Objetivo e gatilho**: quando a FV roda e o que ela resolve.
2. **Fluxo**: diagrama em Mermaid (o GitHub desenha automaticamente).
3. **Atividades**: o papel de cada uma no fluxo.
4. **Sentença**: arquivo `.sql` com a consulta usada.
5. **Pontos de atenção**: o que costuma dar errado.

## Aviso

TOTVS e RM são marcas da TOTVS S.A. Este é um material de estudo independente, sem vínculo com a TOTVS.

## Autor

Daniel Vanderlei Batista, Analista de Sistemas com foco em TOTVS RM e SQL Server.
