using System.Globalization;

namespace Relatorios.Definicao;

/// <summary>
/// Definição declarativa de um relatório em tabela, com agrupamento e totais,
/// no espírito dos relatórios de banda do Crystal Reports: o relatório é descrito
/// uma vez e pode ser calculado para qualquer coleção de dados.
/// </summary>
public sealed class RelatorioTabular<T>
{
    public static readonly CultureInfo CulturaPadrao = CultureInfo.GetCultureInfo("pt-BR");

    public required string Titulo { get; init; }

    public string? Subtitulo { get; init; }

    public required IReadOnlyList<Coluna<T>> Colunas { get; init; }

    /// <summary>Quando informado, as linhas são agrupadas por esta chave, com subtotal por grupo.</summary>
    public Func<T, string>? AgruparPor { get; init; }

    /// <summary>Rótulo exibido antes da chave do grupo (ex.: "Vendedor").</summary>
    public string RotuloGrupo { get; init; } = "Grupo";

    /// <summary>Ordenação das linhas dentro de cada grupo.</summary>
    public Func<IEnumerable<T>, IEnumerable<T>>? Ordenar { get; init; }

    public bool Paisagem { get; init; }

    public CultureInfo Cultura { get; init; } = CulturaPadrao;

    public ResultadoRelatorio Calcular(IEnumerable<T> dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        if (Colunas.Count == 0)
            throw new InvalidOperationException("O relatório precisa de ao menos uma coluna.");

        var lista = dados.ToList();

        IEnumerable<IGrouping<string, T>> grupos = AgruparPor is null
            ? lista.GroupBy(_ => string.Empty)
            : lista.GroupBy(AgruparPor).OrderBy(g => g.Key, StringComparer.Create(Cultura, ignoreCase: true));

        var resultadoGrupos = new List<GrupoCalculado>();
        foreach (var grupo in grupos)
        {
            var linhasGrupo = Ordenar is null ? grupo.ToList() : Ordenar(grupo).ToList();
            resultadoGrupos.Add(new GrupoCalculado(
                grupo.Key,
                linhasGrupo.Select(FormatarLinha).ToList(),
                CalcularTotais(linhasGrupo)));
        }

        return new ResultadoRelatorio
        {
            Titulo = Titulo,
            Subtitulo = Subtitulo,
            RotuloGrupo = AgruparPor is null ? null : RotuloGrupo,
            Paisagem = Paisagem,
            Colunas = Colunas.Select(c => new ColunaCalculada(c.Titulo, c.Alinhamento, c.Largura, c.Total != Agregacao.Nenhuma)).ToList(),
            Grupos = resultadoGrupos,
            TotaisGerais = CalcularTotais(lista),
            QuantidadeRegistros = lista.Count
        };
    }

    private string[] FormatarLinha(T item) =>
        Colunas.Select(c => Formatar(c.Valor(item), c.Formato)).ToArray();

    private string?[] CalcularTotais(IReadOnlyCollection<T> linhas)
    {
        var totais = new string?[Colunas.Count];
        for (var i = 0; i < Colunas.Count; i++)
        {
            var coluna = Colunas[i];
            if (coluna.Total == Agregacao.Nenhuma)
                continue;

            var valores = linhas.Select(coluna.Valor).Where(v => v is not null).ToList();

            if (coluna.Total == Agregacao.Contagem)
            {
                totais[i] = valores.Count.ToString("N0", Cultura);
                continue;
            }

            var numeros = valores.Select(ParaDecimal).ToList();
            decimal? total = coluna.Total switch
            {
                Agregacao.Soma => numeros.Sum(),
                Agregacao.Media => numeros.Count == 0 ? null : numeros.Average(),
                Agregacao.Minimo => numeros.Count == 0 ? null : numeros.Min(),
                Agregacao.Maximo => numeros.Count == 0 ? null : numeros.Max(),
                _ => null
            };

            totais[i] = total is null ? string.Empty : Formatar(total.Value, coluna.Formato ?? "N2");
        }
        return totais;
    }

    private string Formatar(object? valor, string? formato) => valor switch
    {
        null => string.Empty,
        IFormattable f when formato is not null => f.ToString(formato, Cultura),
        IFormattable f => f.ToString(null, Cultura),
        _ => valor.ToString() ?? string.Empty
    };

    private static decimal ParaDecimal(object? valor) => valor switch
    {
        decimal d => d,
        IConvertible c => c.ToDecimal(CultureInfo.InvariantCulture),
        _ => throw new InvalidOperationException($"Não é possível totalizar um valor do tipo {valor?.GetType().Name}.")
    };
}
