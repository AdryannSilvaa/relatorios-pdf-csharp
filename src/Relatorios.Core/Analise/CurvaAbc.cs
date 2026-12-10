namespace Relatorios.Analise;

public enum ClasseAbc { A, B, C }

public sealed record ItemAbc(
    int Posicao,
    string Item,
    decimal Valor,
    decimal Percentual,
    decimal PercentualAcumulado,
    ClasseAbc Classe);

/// <summary>
/// Classificação ABC (Pareto): ordena os itens pelo valor e classifica pela
/// participação acumulada. Por padrão A = até 80%, B = até 95%, C = o restante.
/// </summary>
public static class CurvaAbc
{
    public static IReadOnlyList<ItemAbc> Classificar(
        IEnumerable<(string Item, decimal Valor)> itens,
        decimal limiteA = 0.80m,
        decimal limiteB = 0.95m)
    {
        ArgumentNullException.ThrowIfNull(itens);
        if (limiteA <= 0 || limiteA >= 1 || limiteB <= limiteA || limiteB >= 1)
            throw new ArgumentOutOfRangeException(nameof(limiteA), "Use 0 < limiteA < limiteB < 1.");

        var ordenados = itens
            .Where(i => i.Valor >= 0)
            .GroupBy(i => i.Item)
            .Select(g => (Item: g.Key, Valor: g.Sum(x => x.Valor)))
            .OrderByDescending(i => i.Valor)
            .ThenBy(i => i.Item, StringComparer.Ordinal)
            .ToList();

        var total = ordenados.Sum(i => i.Valor);
        var resultado = new List<ItemAbc>(ordenados.Count);
        decimal acumuladoAnterior = 0;

        for (var i = 0; i < ordenados.Count; i++)
        {
            var (item, valor) = ordenados[i];
            if (total == 0)
            {
                resultado.Add(new ItemAbc(i + 1, item, valor, 0, 0, ClasseAbc.C));
                continue;
            }

            var participacao = valor / total;
            // A classe é decidida pelo acumulado ANTES do item: assim o maior item é sempre A,
            // mesmo que sozinho ultrapasse o limite.
            var classe = acumuladoAnterior < limiteA ? ClasseAbc.A
                       : acumuladoAnterior < limiteB ? ClasseAbc.B
                       : ClasseAbc.C;
            var acumulado = acumuladoAnterior + participacao;

            resultado.Add(new ItemAbc(
                i + 1,
                item,
                valor,
                Math.Round(participacao * 100, 2),
                Math.Round(acumulado * 100, 2),
                classe));

            acumuladoAnterior = acumulado;
        }

        return resultado;
    }
}
