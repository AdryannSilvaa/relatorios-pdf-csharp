namespace Relatorios.Definicao;

public sealed record ColunaCalculada(string Titulo, Alinhamento Alinhamento, float Largura, bool TemTotal);

public sealed record GrupoCalculado(string Chave, IReadOnlyList<string[]> Linhas, string?[] Totais);

/// <summary>
/// Relatório já calculado e formatado: só texto, pronto para ser desenhado em PDF
/// ou exportado para CSV. Separar cálculo de desenho deixa as regras testáveis.
/// </summary>
public sealed class ResultadoRelatorio
{
    public required string Titulo { get; init; }
    public string? Subtitulo { get; init; }
    public string? RotuloGrupo { get; init; }
    public bool Paisagem { get; init; }
    public required IReadOnlyList<ColunaCalculada> Colunas { get; init; }
    public required IReadOnlyList<GrupoCalculado> Grupos { get; init; }
    public required string?[] TotaisGerais { get; init; }
    public int QuantidadeRegistros { get; init; }

    public bool Agrupado => RotuloGrupo is not null;
    public bool TemTotais => Colunas.Any(c => c.TemTotal);
}
