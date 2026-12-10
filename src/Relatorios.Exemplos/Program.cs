using Relatorios.Analise;
using Relatorios.Definicao;
using Relatorios.Exemplos;
using Relatorios.Exportacao;
using Relatorios.Renderizacao;

// Gera os relatórios de exemplo na pasta informada (padrão: ./saida).
var pasta = args.Length > 0 ? args[0] : "saida";
Directory.CreateDirectory(pasta);

var vendas = DadosDeExemplo.Vendas();
var emitidoEm = new DateTime(2026, 12, 10, 8, 0, 0);

// 1) Relatório tabular agrupado por vendedor, com subtotal e total geral.
var vendasPorVendedor = new RelatorioTabular<Venda>
{
    Titulo = "Vendas por vendedor",
    Subtitulo = "Período de 01/09/2026 a 30/11/2026",
    AgruparPor = v => v.Vendedor,
    RotuloGrupo = "Vendedor",
    Ordenar = linhas => linhas.OrderBy(v => v.Data),
    Paisagem = true,
    Colunas =
    [
        new() { Titulo = "Data", Valor = v => v.Data, Formato = "dd/MM/yyyy", Largura = 1.1f },
        new() { Titulo = "Cliente", Valor = v => v.Cliente, Largura = 3f },
        new() { Titulo = "Produto", Valor = v => v.Produto, Largura = 3f },
        new() { Titulo = "Qtd.", Valor = v => v.Quantidade, Alinhamento = Alinhamento.Direita, Total = Agregacao.Soma, Formato = "N0", Largura = 0.7f },
        new() { Titulo = "Unitário", Valor = v => v.ValorUnitario, Formato = "N2", Alinhamento = Alinhamento.Direita, Total = Agregacao.Media, Largura = 1.2f },
        new() { Titulo = "Total (R$)", Valor = v => v.Total, Formato = "N2", Alinhamento = Alinhamento.Direita, Total = Agregacao.Soma, Largura = 1.3f }
    ]
};

var resultado = vendasPorVendedor.Calcular(vendas);
new DocumentoTabular(resultado, emitidoEm).GerarPdf(Path.Combine(pasta, "vendas-por-vendedor.pdf"));
ExportadorCsv.Salvar(resultado, Path.Combine(pasta, "vendas-por-vendedor.csv"));

// 2) Curva ABC de produtos pelo faturamento.
var abc = CurvaAbc.Classificar(vendas.Select(v => (v.Produto, v.Total)));
new DocumentoCurvaAbc("Curva ABC de produtos", "Classificação pelo faturamento do trimestre", abc, emitidoEm)
    .GerarPdf(Path.Combine(pasta, "curva-abc-produtos.pdf"));

// 3) Documento de pedido de venda.
new DocumentoPedido(DadosDeExemplo.Pedido(), emitidoEm).GerarPdf(Path.Combine(pasta, "pedido-001742.pdf"));

Console.WriteLine($"Relatórios gerados em {Path.GetFullPath(pasta)}:");
foreach (var arquivo in Directory.GetFiles(pasta).Order())
    Console.WriteLine($"  {Path.GetFileName(arquivo),-28} {new FileInfo(arquivo).Length / 1024.0:N1} KB");
