using EtlConferencia;

var csv = new[]
{
    "pedido;produto;quantidade;valor",
    "4821;Tecido algodao;3;1260.00",
    "4822;Linha industrial;4;140.00",
    "4823;Produto sem preco;2;ERRO",
};

var etl = new PipelineEtl();
var carga = etl.Executar("vendas.csv", csv);
Console.WriteLine($"Lidas: {carga.LinhasLidas} | Validas: {carga.LinhasValidas} | " +
                  $"Rejeitadas: {carga.LinhasRejeitadas} | Total: {carga.TotalValor:C}");
Console.WriteLine($"Conferencia (1400): {(etl.Conferir(1400m) ? "OK" : "DIVERGENCIA")}");
