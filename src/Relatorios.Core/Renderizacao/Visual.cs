using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Relatorios.Renderizacao;

/// <summary>Elementos visuais compartilhados por todos os relatórios.</summary>
internal static class Visual
{
    public const string CorPrimaria = "#1F4E79";
    public const string CorTextoSecundario = "#757575";
    public const string CorTexto = "#212121";
    public const string CorZebra = "#F5F5F5";
    public const string CorBorda = "#BDBDBD";
    public const string Branco = "#FFFFFF";

    private static int _licencaConfigurada;

    /// <summary>QuestPDF exige declarar a licença. Community é gratuita para pessoas físicas e empresas pequenas.</summary>
    public static void GarantirLicenca()
    {
        if (Interlocked.Exchange(ref _licencaConfigurada, 1) == 0)
            QuestPDF.Settings.License = LicenseType.Community;
    }

    public static void ConfigurarPagina(PageDescriptor page, bool paisagem)
    {
        page.Size(paisagem ? PageSizes.A4.Landscape() : PageSizes.A4);
        page.Margin(1.5f, Unit.Centimetre);
        page.PageColor(Branco);
        page.DefaultTextStyle(s => s.FontSize(9).FontColor(CorTexto));
    }

    public static void Cabecalho(IContainer container, string titulo, string? subtitulo, string? direita = null)
    {
        container.PaddingBottom(10).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Column(textos =>
                {
                    textos.Item().Text(titulo).FontSize(16).SemiBold().FontColor(CorPrimaria);
                    if (!string.IsNullOrWhiteSpace(subtitulo))
                        textos.Item().Text(subtitulo).FontSize(9).FontColor(CorTextoSecundario);
                });

                if (!string.IsNullOrWhiteSpace(direita))
                    row.AutoItem().AlignRight().AlignBottom().Text(direita).FontSize(9).FontColor(CorTextoSecundario);
            });

            col.Item().PaddingTop(6).LineHorizontal(1.5f).LineColor(CorPrimaria);
        });
    }

    public static void Rodape(IContainer container, DateTime emitidoEm, string? sistema)
    {
        container.PaddingTop(6).BorderTop(0.5f).BorderColor(CorBorda).PaddingTop(4).Row(row =>
        {
            row.RelativeItem().Text($"Emitido em {emitidoEm:dd/MM/yyyy HH:mm}" + (sistema is null ? "" : $" · {sistema}"))
                .FontSize(7).FontColor(CorTextoSecundario);

            row.RelativeItem().AlignRight().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontSize(7).FontColor(CorTextoSecundario));
                t.Span("Página ");
                t.CurrentPageNumber();
                t.Span(" de ");
                t.TotalPages();
            });
        });
    }

    public static IContainer CelulaCabecalho(IContainer container) =>
        container.Background(CorPrimaria).PaddingVertical(4).PaddingHorizontal(4)
            .DefaultTextStyle(s => s.FontColor(Branco).SemiBold().FontSize(8));

    public static IContainer Alinhar(IContainer container, Definicao.Alinhamento alinhamento) => alinhamento switch
    {
        Definicao.Alinhamento.Direita => container.AlignRight(),
        Definicao.Alinhamento.Centro => container.AlignCenter(),
        _ => container.AlignLeft()
    };
}
