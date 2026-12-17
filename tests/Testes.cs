using EtlConferencia;

int falhas = 0;
void Verificar(string nome, bool condicao)
{
    Console.WriteLine($"{(condicao ? "OK  " : "FALHA")} {nome}");
    if (!condicao) falhas++;
}

var avisos = new List<string>();
var etl = new PipelineEtl(avisos.Add);
var carga = etl.Executar("vendas.csv", new[]
{
    "pedido;produto;quantidade;valor",
    "1;A;2;100.00",
    "2;B;1;50.00",
    "3;C;0;999.00",   // quantidade invalida
    "4;D;1;ERRO",     // valor invalido
});
Verificar("registro da carga", carga.LinhasLidas == 4 && carga.LinhasValidas == 2);
Verificar("rejeitadas contadas", carga.LinhasRejeitadas == 2);
Verificar("total so das validas", carga.TotalValor == 150m);
Verificar("aviso de rejeicao emitido", avisos.Any(a => a.Contains("AVISO")));
Verificar("conferencia de total", etl.Conferir(150m) && !etl.Conferir(999m));

var etlFalha = new PipelineEtl(avisos.Add);
var falha = etlFalha.Executar("origem-quebrada", Lancar());
Verificar("falha registrada e avisada", !falha.Sucesso && avisos.Any(a => a.Contains("ALERTA")));

static IEnumerable<string> Lancar()
{
    yield return "cabecalho";
    throw new InvalidOperationException("origem indisponivel");
}

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} teste(s) falharam.");
return falhas;
