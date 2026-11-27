// Exemplo ilustrativo da lógica da atividade de código.
// A forma exata de acessar a coleção e executar comandos varia por versão do RM,
// então os métodos ExecutarConsulta/ExecutarComando abaixo são marcadores.

int aplicadas = 0;
int ignoradas = 0;

foreach (var linha in colecaoDePara)
{
    string origem = Convert.ToString(linha["CODORIGEM"]).Trim();
    string destino = Convert.ToString(linha["CODDESTINO"]).Trim();

    if (string.IsNullOrEmpty(origem) || string.IsNullOrEmpty(destino))
    {
        ignoradas++;
        continue;
    }

    bool jaExiste = ExecutarConsulta(
        "SELECT 1 FROM ZDEPARACODIGOS (NOLOCK) WHERE CODCOLIGADA = @COLIGADA AND CODORIGEM = @ORIGEM",
        coligada, origem) != null;

    if (jaExiste)
    {
        ignoradas++;
        continue;
    }

    ExecutarComando(
        "INSERT INTO ZDEPARACODIGOS (CODCOLIGADA, CODORIGEM, CODDESTINO, DESCRICAO) VALUES (@COLIGADA, @ORIGEM, @DESTINO, @DESCRICAO)",
        coligada, origem, destino, Convert.ToString(linha["DESCRICAO"]));

    aplicadas++;
}

mensagemFinal = $"{aplicadas} linha(s) aplicada(s), {ignoradas} ignorada(s).";
