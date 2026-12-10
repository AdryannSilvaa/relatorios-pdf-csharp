using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Relatorios.Definicao;

namespace Relatorios.Renderizacao;

/// <summary>
/// Desenha qualquer <see cref="ResultadoRelatorio"/> como PDF: cabeçalho de tabela
/// repetido em cada página, faixa por grupo, subtotais, total geral e paginação.
/// </summary>
public sealed class DocumentoTabular
{
    private readonly ResultadoRelatorio _relatorio;
    private readonly DateTime _emitidoEm;
    private readonly string? _sistema;

    public DocumentoTabular(ResultadoRelatorio relatorio, DateTime? emitidoEm = null, string? sistema = "relatorios-pdf")
    {
        _relatorio = relatorio ?? throw new ArgumentNullException(nameof(relatorio));
        _emitidoEm = emitidoEm ?? DateTime.Now;
        _sistema = sistema;
        Visual.GarantirLicenca();
    }

    public byte[] GerarPdf() => Criar().GeneratePdf();

    public void GerarPdf(string caminho) => Criar().GeneratePdf(caminho);

    public Document Criar() => Document.Create(documento =>
    {
        documento.Page(page =>
        {
            Visual.ConfigurarPagina(page, _relatorio.Paisagem);
            page.Header().Element(c => Visual.Cabecalho(c, _relatorio.Titulo, _relatorio.Subtitulo,
                $"{_relatorio.QuantidadeRegistros} registro(s)"));
            page.Content().Element(Conteudo);
            page.Footer().Element(c => Visual.Rodape(c, _emitidoEm, _sistema));
        });
    });

    private void Conteudo(IContainer container)
    {
        var colunas = _relatorio.Colunas;
        var quantidade = (uint)colunas.Count;

        container.Table(table =>
        {
            table.ColumnsDefinition(def =>
            {
                foreach (var coluna in colunas)
                    def.RelativeColumn(coluna.Largura);
            });

            table.Header(header =>
            {
                foreach (var coluna in colunas)
                    header.Cell().Element(Visual.CelulaCabecalho).Element(c => Visual.Alinhar(c, coluna.Alinhamento)).Text(coluna.Titulo);
            });

            if (_relatorio.QuantidadeRegistros == 0)
            {
                table.Cell().ColumnSpan(quantidade).PaddingVertical(12).AlignCenter()
                    .Text("Nenhum registro encontrado para os filtros informados.").Italic().FontColor(Visual.CorTextoSecundario);
                return;
            }

            foreach (var grupo in _relatorio.Grupos)
            {
                if (_relatorio.Agrupado)
                {
                    table.Cell().ColumnSpan(quantidade).PaddingTop(8).BorderBottom(1).BorderColor(Visual.CorPrimaria)
                        .PaddingVertical(3).Text($"{_relatorio.RotuloGrupo}: {grupo.Chave}").SemiBold().FontColor(Visual.CorPrimaria);
                }

                var indice = 0;
                foreach (var linha in grupo.Linhas)
                {
                    var fundo = indice++ % 2 == 0 ? Visual.Branco : Visual.CorZebra;
                    for (var i = 0; i < colunas.Count; i++)
                    {
                        var alinhamento = colunas[i].Alinhamento;
                        table.Cell().Background(fundo).PaddingVertical(3).PaddingHorizontal(4)
                            .Element(c => Visual.Alinhar(c, alinhamento)).Text(linha[i]);
                    }
                }

                if (_relatorio.Agrupado && _relatorio.TemTotais)
                    LinhaDeTotais(table, $"Subtotal ({grupo.Linhas.Count})", grupo.Totais, negrito: false);
            }

            if (_relatorio.TemTotais)
                LinhaDeTotais(table, "Total geral", _relatorio.TotaisGerais, negrito: true);
        });
    }

    private void LinhaDeTotais(TableDescriptor table, string rotulo, string?[] totais, bool negrito)
    {
        for (var i = 0; i < _relatorio.Colunas.Count; i++)
        {
            var coluna = _relatorio.Colunas[i];
            var texto = totais[i] ?? (i == 0 ? rotulo : string.Empty);

            var celula = table.Cell().BorderTop(negrito ? 1f : 0.5f).BorderColor(negrito ? Visual.CorPrimaria : Visual.CorBorda)
                .PaddingVertical(3).PaddingHorizontal(4)
                .Element(c => Visual.Alinhar(c, totais[i] is null ? Alinhamento.Esquerda : coluna.Alinhamento));

            var span = celula.Text(texto);
            if (negrito)
                span.Bold();
            else
                span.SemiBold();
        }
    }
}
