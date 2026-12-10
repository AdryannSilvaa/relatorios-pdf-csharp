namespace Relatorios.Definicao;

public enum Alinhamento { Esquerda, Centro, Direita }

public enum Agregacao { Nenhuma, Soma, Media, Contagem, Minimo, Maximo }

/// <summary>
/// Uma coluna do relatório: de onde vem o valor, como formatar e se tem total no rodapé.
/// </summary>
public sealed class Coluna<T>
{
    public required string Titulo { get; init; }

    public required Func<T, object?> Valor { get; init; }

    /// <summary>Formato .NET aplicado a valores IFormattable (ex.: "N2", "C2", "dd/MM/yyyy").</summary>
    public string? Formato { get; init; }

    public Alinhamento Alinhamento { get; init; } = Alinhamento.Esquerda;

    /// <summary>Largura relativa da coluna no PDF.</summary>
    public float Largura { get; init; } = 1f;

    public Agregacao Total { get; init; } = Agregacao.Nenhuma;
}
