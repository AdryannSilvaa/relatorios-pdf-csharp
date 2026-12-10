using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Relatorios.Analise;

namespace Relatorios.Renderizacao;

/// <summary>
/// Relatório de curva ABC: resumo por classe, gráfico de barras desenhado com
/// os próprios elementos do QuestPDF (sem imagens) e tabela detalhada.
/// </summary>
public sealed class DocumentoCurvaAbc
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly Dictionary<ClasseAbc, string> CorDaClasse = new()
    {
        [ClasseAbc.A] = "#2E7D32",
        [ClasseAbc.B] = "#F9A825",
        [ClasseAbc.C] = "#C62828"
    };

    private readonly string _titulo;
    private readonly string? _subtitulo;
    private readonly IReadOnlyList<ItemAbc> _itens;
    private readonly DateTime _emitidoEm;
    private readonly int _itensNoGrafico;

    public DocumentoCurvaAbc(string titulo, string? subtitulo, IReadOnlyList<ItemAbc> itens,
        DateTime? emitidoEm = null, int itensNoGrafico = 15)
    {
        _titulo = titulo;
        _subtitulo = subtitulo;
        _itens = itens ?? throw new ArgumentNullException(nameof(itens));
        _emitidoEm = emitidoEm ?? DateTime.Now;
        _itensNoGrafico = Math.Max(1, itensNoGrafico);
        Visual.GarantirLicenca();
    }

    public byte[] GerarPdf() => Criar().GeneratePdf();

    public void GerarPdf(string caminho) => Criar().GeneratePdf(caminho);

    public Document Criar() => Document.Create(documento =>
    {
        documento.Page(page =>
        {
            Visual.ConfigurarPagina(page, paisagem: false);
            page.Header().Element(c => Visual.Cabecalho(c, _titulo, _subtitulo, $"{_itens.Count} item(ns)"));
            page.Content().Column(col =>
            {
                col.Spacing(14);
                col.Item().Element(Resumo);
                col.Item().Element(Grafico);
                col.Item().Element(Tabela);
            });
            page.Footer().Element(c => Visual.Rodape(c, _emitidoEm, "relatorios-pdf"));
        });
    });

    private void Resumo(IContainer container)
    {
        var total = _itens.Sum(i => i.Valor);
        container.Row(row =>
        {
            row.Spacing(10);
            foreach (var classe in Enum.GetValues<ClasseAbc>())
            {
                var daClasse = _itens.Where(i => i.Classe == classe).ToList();
                var valor = daClasse.Sum(i => i.Valor);
                var participacao = total == 0 ? 0 : valor / total * 100;

                row.RelativeItem().Border(1).BorderColor(CorDaClasse[classe]).Padding(8).Column(c =>
                {
                    c.Item().Text($"Classe {classe}").SemiBold().FontColor(CorDaClasse[classe]).FontSize(11);
                    c.Item().Text($"{daClasse.Count} item(ns) · {participacao.ToString("N1", Cultura)}% do valor");
                    c.Item().Text(valor.ToString("C2", Cultura)).Bold().FontSize(12);
                });
            }
        });
    }

    private void Grafico(IContainer container)
    {
        var topo = _itens.Take(_itensNoGrafico).ToList();
        var maior = topo.Count == 0 ? 0 : topo.Max(i => i.Valor);

        container.Column(col =>
        {
            col.Spacing(3);
            col.Item().PaddingBottom(4).Text($"Top {topo.Count} por valor").SemiBold().FontColor(Visual.CorPrimaria);

            foreach (var item in topo)
            {
                var proporcao = maior == 0 ? 0f : (float)(item.Valor / maior);
                col.Item().Row(row =>
                {
                    row.ConstantItem(150).Text(item.Item).FontSize(8);
                    row.RelativeItem().PaddingHorizontal(6).AlignMiddle().Row(barra =>
                    {
                        barra.RelativeItem(Math.Max(proporcao, 0.001f)).Height(9).Background(CorDaClasse[item.Classe]);
                        barra.RelativeItem(Math.Max(1f - proporcao, 0.001f)).Height(9);
                    });
                    row.ConstantItem(80).AlignRight().Text(item.Valor.ToString("N2", Cultura)).FontSize(8);
                });
            }
        });
    }

    private void Tabela(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.ConstantColumn(28);
                c.RelativeColumn(4);
                c.RelativeColumn(2);
                c.RelativeColumn(1.3f);
                c.RelativeColumn(1.3f);
                c.ConstantColumn(40);
            });

            table.Header(h =>
            {
                h.Cell().Element(Visual.CelulaCabecalho).Text("#");
                h.Cell().Element(Visual.CelulaCabecalho).Text("Item");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("Valor");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("%");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("% acum.");
                h.Cell().Element(Visual.CelulaCabecalho).AlignCenter().Text("Classe");
            });

            var indice = 0;
            foreach (var item in _itens)
            {
                var fundo = indice++ % 2 == 0 ? Visual.Branco : Visual.CorZebra;
                IContainer Celula(IContainer c) => c.Background(fundo).PaddingVertical(2).PaddingHorizontal(4);

                table.Cell().Element(Celula).Text(item.Posicao.ToString(Cultura));
                table.Cell().Element(Celula).Text(item.Item);
                table.Cell().Element(Celula).AlignRight().Text(item.Valor.ToString("N2", Cultura));
                table.Cell().Element(Celula).AlignRight().Text(item.Percentual.ToString("N2", Cultura));
                table.Cell().Element(Celula).AlignRight().Text(item.PercentualAcumulado.ToString("N2", Cultura));
                table.Cell().Element(Celula).AlignCenter().Text(item.Classe.ToString()).Bold().FontColor(CorDaClasse[item.Classe]);
            }
        });
    }
}
