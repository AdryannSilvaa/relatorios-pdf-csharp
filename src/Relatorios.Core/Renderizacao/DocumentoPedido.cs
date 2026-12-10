using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Relatorios.Documentos;

namespace Relatorios.Renderizacao;

/// <summary>
/// Documento de pedido de venda: dados da empresa e do cliente, itens com desconto,
/// quadro de totais e observações. O tipo de layout que normalmente se faz em Crystal Reports.
/// </summary>
public sealed class DocumentoPedido
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private readonly Pedido _pedido;
    private readonly DateTime _emitidoEm;

    public DocumentoPedido(Pedido pedido, DateTime? emitidoEm = null)
    {
        _pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));
        _pedido.Validar();
        _emitidoEm = emitidoEm ?? DateTime.Now;
        Visual.GarantirLicenca();
    }

    public byte[] GerarPdf() => Criar().GeneratePdf();

    public void GerarPdf(string caminho) => Criar().GeneratePdf(caminho);

    public Document Criar() => Document.Create(documento =>
    {
        documento.Page(page =>
        {
            Visual.ConfigurarPagina(page, paisagem: false);
            page.Header().Element(Cabecalho);
            page.Content().PaddingTop(10).Column(col =>
            {
                col.Spacing(12);
                col.Item().Element(QuadroCliente);
                col.Item().Element(TabelaItens);
                col.Item().AlignRight().Element(QuadroTotais);
                if (!string.IsNullOrWhiteSpace(_pedido.Observacoes))
                    col.Item().Element(Observacoes);
            });
            page.Footer().Element(c => Visual.Rodape(c, _emitidoEm, "relatorios-pdf"));
        });
    });

    private void Cabecalho(IContainer container)
    {
        var empresa = _pedido.Empresa;
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(empresa.RazaoSocial).FontSize(14).Bold().FontColor(Visual.CorPrimaria);
                col.Item().Text($"CNPJ {empresa.Cnpj}").FontColor(Visual.CorTextoSecundario);
                col.Item().Text(empresa.Endereco).FontColor(Visual.CorTextoSecundario);
                col.Item().Text($"Telefone {empresa.Telefone}").FontColor(Visual.CorTextoSecundario);
            });

            row.ConstantItem(160).Background(Visual.CorPrimaria).Padding(10).Column(col =>
            {
                col.Item().AlignCenter().Text("PEDIDO DE VENDA").FontColor(Visual.Branco).FontSize(9).SemiBold();
                col.Item().AlignCenter().Text($"Nº {_pedido.Numero:D6}").FontColor(Visual.Branco).FontSize(16).Bold();
                col.Item().AlignCenter().Text($"Emissão {_pedido.Emissao:dd/MM/yyyy}").FontColor(Visual.Branco).FontSize(8);
            });
        });
    }

    private void QuadroCliente(IContainer container)
    {
        var cliente = _pedido.Cliente;
        container.Border(0.5f).BorderColor(Visual.CorBorda).Padding(8).Column(col =>
        {
            col.Spacing(2);
            col.Item().Text("CLIENTE").FontSize(7).SemiBold().FontColor(Visual.CorTextoSecundario);
            col.Item().Text(cliente.Nome).FontSize(11).SemiBold();
            col.Item().Text($"CPF/CNPJ {cliente.Documento}");
            col.Item().Text($"{cliente.Endereco} · {cliente.Cidade}");
            if (!string.IsNullOrWhiteSpace(_pedido.CondicaoPagamento))
                col.Item().PaddingTop(4).Text($"Condição de pagamento: {_pedido.CondicaoPagamento}").Italic();
        });
    }

    private void TabelaItens(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.ConstantColumn(55);
                c.RelativeColumn(4);
                c.ConstantColumn(45);
                c.ConstantColumn(28);
                c.ConstantColumn(60);
                c.ConstantColumn(45);
                c.ConstantColumn(65);
            });

            table.Header(h =>
            {
                h.Cell().Element(Visual.CelulaCabecalho).Text("Código");
                h.Cell().Element(Visual.CelulaCabecalho).Text("Descrição");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("Qtd.");
                h.Cell().Element(Visual.CelulaCabecalho).AlignCenter().Text("Un");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("Preço");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("Desc.%");
                h.Cell().Element(Visual.CelulaCabecalho).AlignRight().Text("Total");
            });

            var indice = 0;
            foreach (var item in _pedido.Itens)
            {
                var fundo = indice++ % 2 == 0 ? Visual.Branco : Visual.CorZebra;
                IContainer Celula(IContainer c) => c.Background(fundo).PaddingVertical(3).PaddingHorizontal(4);

                table.Cell().Element(Celula).Text(item.Codigo);
                table.Cell().Element(Celula).Text(item.Descricao);
                table.Cell().Element(Celula).AlignRight().Text(item.Quantidade.ToString("0.###", Cultura));
                table.Cell().Element(Celula).AlignCenter().Text(item.Unidade);
                table.Cell().Element(Celula).AlignRight().Text(item.PrecoUnitario.ToString("N2", Cultura));
                table.Cell().Element(Celula).AlignRight().Text(item.PercentualDesconto == 0 ? "-" : item.PercentualDesconto.ToString("0.##", Cultura));
                table.Cell().Element(Celula).AlignRight().Text(item.Total.ToString("N2", Cultura));
            }
        });
    }

    private void QuadroTotais(IContainer container)
    {
        container.Width(220).Border(0.5f).BorderColor(Visual.CorBorda).Padding(8).Column(col =>
        {
            col.Spacing(3);
            Linha(col, "Total bruto", _pedido.TotalBruto);
            Linha(col, "Descontos", -_pedido.TotalDescontos);
            Linha(col, "Frete", _pedido.Frete);
            col.Item().PaddingTop(4).BorderTop(1).BorderColor(Visual.CorPrimaria).PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text("TOTAL DO PEDIDO").Bold().FontColor(Visual.CorPrimaria);
                row.AutoItem().Text(_pedido.TotalPedido.ToString("C2", Cultura)).Bold().FontSize(12).FontColor(Visual.CorPrimaria);
            });
        });

        static void Linha(ColumnDescriptor col, string rotulo, decimal valor) =>
            col.Item().Row(row =>
            {
                row.RelativeItem().Text(rotulo);
                row.AutoItem().Text(valor.ToString("C2", Cultura));
            });
    }

    private void Observacoes(IContainer container)
    {
        container.Background(Visual.CorZebra).Padding(8).Column(col =>
        {
            col.Item().Text("OBSERVAÇÕES").FontSize(7).SemiBold().FontColor(Visual.CorTextoSecundario);
            col.Item().Text(_pedido.Observacoes!);
        });
    }
}
