using System.Text;
using Relatorios.Analise;
using Relatorios.Definicao;
using Relatorios.Documentos;
using Relatorios.Exemplos;
using Relatorios.Renderizacao;

namespace Relatorios.Tests;

public class PdfTests
{
    private static readonly DateTime Emissao = new(2026, 12, 10, 8, 0, 0);

    private static void AssertPdfValido(byte[] pdf)
    {
        Assert.True(pdf.Length > 1000, $"PDF muito pequeno: {pdf.Length} bytes");
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdf, 0, 5));
        Assert.Contains("%%EOF", Encoding.ASCII.GetString(pdf, pdf.Length - 32, 32));
    }

    [Fact]
    public void Gera_relatorio_tabular_agrupado()
    {
        var definicao = new RelatorioTabular<Venda>
        {
            Titulo = "Vendas por vendedor",
            AgruparPor = v => v.Vendedor,
            RotuloGrupo = "Vendedor",
            Paisagem = true,
            Colunas =
            [
                new() { Titulo = "Data", Valor = v => v.Data, Formato = "dd/MM/yyyy" },
                new() { Titulo = "Produto", Valor = v => v.Produto, Largura = 3 },
                new() { Titulo = "Total", Valor = v => v.Total, Formato = "N2", Alinhamento = Alinhamento.Direita, Total = Agregacao.Soma }
            ]
        };

        var pdf = new DocumentoTabular(definicao.Calcular(DadosDeExemplo.Vendas()), Emissao).GerarPdf();

        AssertPdfValido(pdf);
    }

    [Fact]
    public void Gera_relatorio_tabular_sem_registros()
    {
        var definicao = new RelatorioTabular<Venda>
        {
            Titulo = "Vazio",
            Colunas = [new() { Titulo = "Produto", Valor = v => v.Produto }]
        };

        AssertPdfValido(new DocumentoTabular(definicao.Calcular([]), Emissao).GerarPdf());
    }

    [Fact]
    public void Gera_curva_abc()
    {
        var abc = CurvaAbc.Classificar(DadosDeExemplo.Vendas().Select(v => (v.Produto, v.Total)));
        AssertPdfValido(new DocumentoCurvaAbc("Curva ABC", null, abc, Emissao).GerarPdf());
    }

    [Fact]
    public void Gera_pedido()
    {
        AssertPdfValido(new DocumentoPedido(DadosDeExemplo.Pedido(), Emissao).GerarPdf());
    }

    [Fact]
    public void Dados_de_exemplo_sao_deterministicos()
    {
        var a = DadosDeExemplo.Vendas();
        var b = DadosDeExemplo.Vendas();
        Assert.Equal(a, b);
    }
}

public class PedidoTests
{
    [Fact]
    public void Calcula_totais_com_desconto_por_item_e_frete()
    {
        var pedido = DadosDeExemplo.Pedido();

        // 2 x 1990 = 3980 (-10% = 398) | 2 x 1290 = 2580 | 2 x 459 = 918 (-5% = 45,90) | 2 x 399 = 798 | 20 x 24,90 = 498
        Assert.Equal(8774.00m, pedido.TotalBruto);
        Assert.Equal(443.90m, pedido.TotalDescontos);
        Assert.Equal(8330.10m, pedido.TotalItens);
        Assert.Equal(8415.10m, pedido.TotalPedido);
    }

    [Fact]
    public void Pedido_sem_itens_e_rejeitado()
    {
        var pedido = new Pedido
        {
            Numero = 1,
            Emissao = DateTime.Today,
            Empresa = new Empresa("E", "1", "R", "T"),
            Cliente = new Cliente("C", "2", "R", "Bauru"),
            Itens = []
        };

        Assert.Throws<InvalidOperationException>(() => new DocumentoPedido(pedido));
    }

    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(1, -1, 0)]
    [InlineData(1, 10, 101)]
    public void Item_invalido_e_rejeitado(int quantidade, int preco, int desconto)
    {
        var pedido = new Pedido
        {
            Numero = 1,
            Emissao = DateTime.Today,
            Empresa = new Empresa("E", "1", "R", "T"),
            Cliente = new Cliente("C", "2", "R", "Bauru"),
            Itens = [new ItemPedido("X", "Item", quantidade, "UN", preco, desconto)]
        };

        Assert.Throws<InvalidOperationException>(pedido.Validar);
    }
}
