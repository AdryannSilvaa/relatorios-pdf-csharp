using System.Text;
using Relatorios.Definicao;

namespace Relatorios.Exportacao;

/// <summary>Exporta um relatório calculado para CSV com ';' (abre direto no Excel em pt-BR).</summary>
public static class ExportadorCsv
{
    public static string Exportar(ResultadoRelatorio relatorio, char separador = ';')
    {
        ArgumentNullException.ThrowIfNull(relatorio);
        var sb = new StringBuilder();

        var cabecalho = relatorio.Colunas.Select(c => c.Titulo);
        if (relatorio.Agrupado)
            cabecalho = cabecalho.Prepend(relatorio.RotuloGrupo!);
        EscreverLinha(sb, cabecalho, separador);

        foreach (var grupo in relatorio.Grupos)
        {
            foreach (var linha in grupo.Linhas)
            {
                IEnumerable<string> campos = linha;
                if (relatorio.Agrupado)
                    campos = campos.Prepend(grupo.Chave);
                EscreverLinha(sb, campos, separador);
            }
        }

        if (relatorio.TemTotais)
        {
            IEnumerable<string> totais = relatorio.TotaisGerais.Select(t => t ?? string.Empty);
            if (relatorio.Agrupado)
                totais = totais.Prepend("TOTAL GERAL");
            EscreverLinha(sb, totais, separador);
        }

        return sb.ToString();
    }

    public static void Salvar(ResultadoRelatorio relatorio, string caminho) =>
        File.WriteAllText(caminho, Exportar(relatorio), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

    private static void EscreverLinha(StringBuilder sb, IEnumerable<string> campos, char separador)
    {
        sb.Append(string.Join(separador, campos.Select(c => Escapar(c, separador))));
        sb.Append("\r\n");
    }

    internal static string Escapar(string campo, char separador)
    {
        if (campo.IndexOfAny([separador, '"', '\r', '\n']) < 0)
            return campo;
        return "\"" + campo.Replace("\"", "\"\"") + "\"";
    }
}
