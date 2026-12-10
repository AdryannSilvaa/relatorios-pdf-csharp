using Relatorios.Analise;

namespace Relatorios.Tests;

public class CurvaAbcTests
{
    [Fact]
    public void Classifica_pelo_acumulado_anterior()
    {
        // Total 1000: 600 (60%), 250 (85%), 100 (95%), 50 (100%)
        var itens = new[] { ("C", 100m), ("A", 600m), ("D", 50m), ("B", 250m) };

        var abc = CurvaAbc.Classificar(itens);

        Assert.Equal(new[] { "A", "B", "C", "D" }, abc.Select(i => i.Item));
        Assert.Equal(new[] { ClasseAbc.A, ClasseAbc.A, ClasseAbc.B, ClasseAbc.C }, abc.Select(i => i.Classe));
        Assert.Equal(new[] { 60m, 85m, 95m, 100m }, abc.Select(i => i.PercentualAcumulado));
        Assert.Equal(new[] { 1, 2, 3, 4 }, abc.Select(i => i.Posicao));
    }

    [Fact]
    public void Maior_item_e_sempre_classe_A()
    {
        var abc = CurvaAbc.Classificar([("Único grande", 990m), ("Pequeno", 10m)]);
        Assert.Equal(ClasseAbc.A, abc[0].Classe);
        Assert.Equal(99m, abc[0].Percentual);
    }

    [Fact]
    public void Soma_itens_repetidos_antes_de_classificar()
    {
        var abc = CurvaAbc.Classificar([("X", 10m), ("Y", 15m), ("X", 10m)]);

        Assert.Equal(2, abc.Count);
        Assert.Equal(("X", 20m), (abc[0].Item, abc[0].Valor));
    }

    [Fact]
    public void Ignora_valores_negativos_e_trata_total_zero()
    {
        var abc = CurvaAbc.Classificar([("Devolução", -50m), ("Zerado", 0m)]);

        var unico = Assert.Single(abc);
        Assert.Equal(ClasseAbc.C, unico.Classe);
        Assert.Equal(0m, unico.Percentual);
    }

    [Fact]
    public void Lista_vazia_retorna_vazio()
    {
        Assert.Empty(CurvaAbc.Classificar([]));
    }

    [Theory]
    [InlineData(0.0, 0.9)]
    [InlineData(0.9, 0.8)]
    [InlineData(0.8, 1.0)]
    public void Rejeita_limites_invalidos(double a, double b)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CurvaAbc.Classificar([("X", 1m)], (decimal)a, (decimal)b));
    }
}
