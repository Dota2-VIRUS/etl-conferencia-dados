namespace EtlConferencia;

public sealed record LinhaVenda(string PedidoId, string Produto, int Quantidade, decimal Valor);

/// <summary>Registro de cada carga: quantas linhas, de onde, a que horas, resultado.</summary>
public sealed record RegistroCarga(
    DateTimeOffset Inicio, string Origem, int LinhasLidas, int LinhasValidas,
    int LinhasRejeitadas, decimal TotalValor, bool Sucesso, string? Erro);

/// <summary>
/// ETL com registro de carga, conferencia de totais e aviso de falha.
/// Dado certo, na hora certa — e quando nao roda, avisa em vez de silencio.
/// </summary>
public sealed class PipelineEtl
{
    private readonly Action<string> _avisar;
    public List<RegistroCarga> Historico { get; } = new();

    public PipelineEtl(Action<string>? avisar = null) => _avisar = avisar ?? Console.WriteLine;

    public RegistroCarga Executar(string origem, IEnumerable<string> linhasCsv)
    {
        var inicio = DateTimeOffset.Now;
        try
        {
            var validas = new List<LinhaVenda>();
            int lidas = 0, rejeitadas = 0;
            foreach (var linha in linhasCsv.Skip(1)) // cabecalho
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;
                lidas++;
                var p = linha.Split(';');
                if (p.Length == 4
                    && int.TryParse(p[2], out var qtd) && qtd > 0
                    && decimal.TryParse(p[3], System.Globalization.NumberStyles.Any,
                           System.Globalization.CultureInfo.InvariantCulture, out var valor) && valor >= 0)
                    validas.Add(new LinhaVenda(p[0], p[1], qtd, valor));
                else
                    rejeitadas++; // linha invalida nao entra disfarcada de dado bom
            }

            var registro = new RegistroCarga(inicio, origem, lidas, validas.Count,
                rejeitadas, validas.Sum(v => v.Valor), Sucesso: true, Erro: null);
            Historico.Add(registro);

            if (rejeitadas > 0)
                _avisar($"AVISO: carga de {origem} com {rejeitadas} linha(s) rejeitada(s) de {lidas}.");
            return registro;
        }
        catch (Exception ex)
        {
            var registro = new RegistroCarga(inicio, origem, 0, 0, 0, 0, false, ex.Message);
            Historico.Add(registro);
            _avisar($"ALERTA: ETL de {origem} FALHOU: {ex.Message}");
            return registro;
        }
    }

    /// <summary>Conferencia: total esperado x total carregado.</summary>
    public bool Conferir(decimal totalEsperado) =>
        Historico.LastOrDefault(r => r.Sucesso)?.TotalValor == totalEsperado;
}
