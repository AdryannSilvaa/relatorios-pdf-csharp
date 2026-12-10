namespace Relatorios.Documentos;

public sealed record Empresa(string RazaoSocial, string Cnpj, string Endereco, string Telefone);

public sealed record Cliente(string Nome, string Documento, string Endereco, string Cidade);

public sealed record ItemPedido(
    string Codigo,
    string Descricao,
    decimal Quantidade,
    string Unidade,
    decimal PrecoUnitario,
    decimal PercentualDesconto = 0)
{
    public decimal Bruto => Math.Round(Quantidade * PrecoUnitario, 2);
    public decimal Desconto => Math.Round(Bruto * PercentualDesconto / 100m, 2);
    public decimal Total => Bruto - Desconto;
}

public sealed class Pedido
{
    public required int Numero { get; init; }
    public required DateTime Emissao { get; init; }
    public required Empresa Empresa { get; init; }
    public required Cliente Cliente { get; init; }
    public required IReadOnlyList<ItemPedido> Itens { get; init; }
    public decimal Frete { get; init; }
    public string? CondicaoPagamento { get; init; }
    public string? Observacoes { get; init; }

    public decimal TotalBruto => Itens.Sum(i => i.Bruto);
    public decimal TotalDescontos => Itens.Sum(i => i.Desconto);
    public decimal TotalItens => Itens.Sum(i => i.Total);
    public decimal TotalPedido => TotalItens + Frete;

    public void Validar()
    {
        if (Itens.Count == 0)
            throw new InvalidOperationException("O pedido precisa ter ao menos um item.");
        if (Frete < 0)
            throw new InvalidOperationException("O frete não pode ser negativo.");
        foreach (var item in Itens)
        {
            if (item.Quantidade <= 0)
                throw new InvalidOperationException($"Quantidade inválida no item {item.Codigo}.");
            if (item.PrecoUnitario < 0)
                throw new InvalidOperationException($"Preço inválido no item {item.Codigo}.");
            if (item.PercentualDesconto is < 0 or > 100)
                throw new InvalidOperationException($"Desconto inválido no item {item.Codigo}.");
        }
    }
}
