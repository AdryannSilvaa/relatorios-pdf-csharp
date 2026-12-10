using Relatorios.Definicao;
using Relatorios.Exportacao;

namespace Relatorios.Tests;

public class RelatorioTabularTests
{
    private sealed record Linha(string Setor, string Nome, decimal Valor, int Qtd, DateTime Data);

    private static readonly Linha[] Dados =
    [
        new("Vendas", "Ana", 1234.5m, 2, new DateTime(2026, 1, 5)),
        new("Vendas", "Bruno", 100m, 1, new DateTime(2026, 1, 6)),
        new("Compras", "Carla", 50.25m, 4, new DateTime(2026, 1, 7)),
    ];

    private static RelatorioTabular<Linha> CriarDefinicao(bool agrupar = true, Agregacao totalValor = Agregacao.Soma) => new()
    {
        Titulo = "Teste",
        AgruparPor = agrupar ? l => l.Setor : null,
        RotuloGrupo = "Setor",
        Colunas =
        [
            new() { Titulo = "Nome", Valor = l => l.Nome },
            new() { Titulo = "Data", Valor = l => l.Data, Formato = "dd/MM/yyyy" },
            new() { Titulo = "Qtd", Valor = l => l.Qtd, Total = Agregacao.Contagem },
            new() { Titulo = "Valor", Valor = l => l.Valor, Formato = "N2", Total = totalValor, Alinhamento = Alinhamento.Direita }
        ]
    };

    [Fact]
    public void Agrupa_ordenando_grupos_e_calcula_subtotais()
    {
        var r = CriarDefinicao().Calcular(Dados);

        Assert.True(r.Agrupado);
        Assert.Equal(new[] { "Compras", "Vendas" }, r.Grupos.Select(g => g.Chave));
        Assert.Equal("50,25", r.Grupos[0].Totais[3]);
        Assert.Equal("1.334,50", r.Grupos[1].Totais[3]);
        Assert.Equal("1.384,75", r.TotaisGerais[3]);
        Assert.Equal(3, r.QuantidadeRegistros);
    }

    [Fact]
    public void Formata_com_cultura_pt_BR()
    {
        var r = CriarDefinicao(agrupar: false).Calcular(Dados);
        var ana = r.Grupos.Single().Linhas[0];

        Assert.Equal(new[] { "Ana", "05/01/2026", "2", "1.234,50" }, ana);
    }

    [Fact]
    public void Colunas_sem_total_ficam_nulas_e_contagem_conta_registros()
    {
        var r = CriarDefinicao(agrupar: false).Calcular(Dados);

        Assert.Null(r.TotaisGerais[0]);
        Assert.Null(r.TotaisGerais[1]);
        Assert.Equal("3", r.TotaisGerais[2]);
    }

    [Theory]
    [InlineData(Agregacao.Media, "461,58")]
    [InlineData(Agregacao.Minimo, "50,25")]
    [InlineData(Agregacao.Maximo, "1.234,50")]
    public void Outras_agregacoes(Agregacao agregacao, string esperado)
    {
        var r = CriarDefinicao(agrupar: false, totalValor: agregacao).Calcular(Dados);
        Assert.Equal(esperado, r.TotaisGerais[3]);
    }

    [Fact]
    public void Sem_dados_gera_relatorio_vazio_com_totais_zerados()
    {
        var r = CriarDefinicao(agrupar: false).Calcular([]);

        Assert.Equal(0, r.QuantidadeRegistros);
        Assert.Equal("0,00", r.TotaisGerais[3]);
        Assert.Equal("0", r.TotaisGerais[2]);
    }

    [Fact]
    public void Exige_ao_menos_uma_coluna()
    {
        var def = new RelatorioTabular<Linha> { Titulo = "x", Colunas = [] };
        Assert.Throws<InvalidOperationException>(() => def.Calcular(Dados));
    }

    [Fact]
    public void Csv_tem_coluna_de_grupo_total_geral_e_escapa_separador()
    {
        var dados = Dados.Append(new Linha("Vendas", "Silva; Filho", 1m, 1, new DateTime(2026, 1, 8)));
        var csv = ExportadorCsv.Exportar(CriarDefinicao().Calcular(dados));
        var linhas = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("Setor;Nome;Data;Qtd;Valor", linhas[0]);
        Assert.Equal("Compras;Carla;07/01/2026;4;50,25", linhas[1]);
        Assert.Contains("Vendas;\"Silva; Filho\";08/01/2026;1;1,00", linhas);
        Assert.Equal("TOTAL GERAL;;;4;1.385,75", linhas[^1]);
    }
}
