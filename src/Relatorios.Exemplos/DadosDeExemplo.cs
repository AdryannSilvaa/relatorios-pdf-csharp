using Relatorios.Documentos;

namespace Relatorios.Exemplos;

public sealed record Venda(DateTime Data, string Vendedor, string Cliente, string Produto, int Quantidade, decimal ValorUnitario)
{
    public decimal Total => Quantidade * ValorUnitario;
}

/// <summary>Dados fictícios e determinísticos (semente fixa) para gerar sempre os mesmos PDFs.</summary>
public static class DadosDeExemplo
{
    private static readonly string[] Vendedores = ["Ana Paula", "Bruno Costa", "Carla Mendes", "Diego Rocha"];
    private static readonly string[] Clientes =
    [
        "Mercado Bom Preço", "Padaria Pão Quente", "Auto Peças Bauru", "Farmácia Vida",
        "Loja do Construtor", "Restaurante Sabor Caseiro", "Papelaria Central", "Pet Shop Amigo Fiel"
    ];
    private static readonly (string Nome, decimal Preco)[] Produtos =
    [
        ("Notebook 15\"", 3899.00m), ("Monitor 24\"", 899.90m), ("Teclado mecânico", 349.90m),
        ("Mouse sem fio", 89.90m), ("Impressora térmica", 1290.00m), ("Leitor de código de barras", 459.00m),
        ("Nobreak 1200VA", 799.00m), ("SSD 1TB", 429.90m), ("Cabo de rede (caixa)", 389.00m),
        ("Roteador Wi-Fi 6", 549.00m), ("Webcam Full HD", 219.90m), ("Headset USB", 179.90m),
        ("Switch 24 portas", 1149.00m), ("Gaveta de dinheiro", 399.00m), ("Etiquetas (rolo)", 24.90m),
        ("Licença de software PDV", 1990.00m), ("Memória 16GB", 289.90m), ("Hub USB-C", 159.90m)
    ];

    public static IReadOnlyList<Venda> Vendas(int quantidade = 180, int semente = 42)
    {
        var aleatorio = new Random(semente);
        var inicio = new DateTime(2026, 9, 1);
        var vendas = new List<Venda>(quantidade);

        for (var i = 0; i < quantidade; i++)
        {
            // Pesos desiguais para a curva ABC ficar realista: poucos produtos concentram o faturamento.
            var indiceProduto = (int)Math.Floor(Math.Pow(aleatorio.NextDouble(), 1.8) * Produtos.Length);
            var (nome, preco) = Produtos[indiceProduto];
            vendas.Add(new Venda(
                inicio.AddDays(aleatorio.Next(0, 91)),
                Vendedores[aleatorio.Next(Vendedores.Length)],
                Clientes[aleatorio.Next(Clientes.Length)],
                nome,
                aleatorio.Next(1, 6),
                preco));
        }

        return vendas.OrderBy(v => v.Data).ToList();
    }

    public static Pedido Pedido() => new()
    {
        Numero = 1742,
        Emissao = new DateTime(2026, 12, 10),
        Empresa = new Empresa("Tech Bauru Comércio de Informática Ltda.", "12.345.678/0001-95",
            "Av. Nações Unidas, 1000 - Centro, Bauru/SP", "(14) 3000-0000"),
        Cliente = new Cliente("Mercado Bom Preço Ltda.", "98.765.432/0001-10",
            "Rua Araújo Leite, 250 - Vila Cidade Universitária", "Bauru/SP"),
        CondicaoPagamento = "30/60/90 dias - boleto",
        Frete = 85.00m,
        Itens =
        [
            new ItemPedido("PDV-001", "Licença de software PDV", 2, "UN", 1990.00m, 10),
            new ItemPedido("HW-104", "Impressora térmica", 2, "UN", 1290.00m),
            new ItemPedido("HW-221", "Leitor de código de barras", 2, "UN", 459.00m, 5),
            new ItemPedido("HW-330", "Gaveta de dinheiro", 2, "UN", 399.00m),
            new ItemPedido("CON-015", "Etiquetas (rolo)", 20, "RL", 24.90m)
        ],
        Observacoes = "Entrega e instalação inclusas. Garantia de 12 meses para os equipamentos. " +
                      "Os dados deste pedido são fictícios e servem apenas como exemplo."
    };
}
