# Relatórios PDF em C# (QuestPDF)

[![ci](https://github.com/AdryannSilvaa/relatorios-pdf-csharp/actions/workflows/ci.yml/badge.svg)](https://github.com/AdryannSilvaa/relatorios-pdf-csharp/actions/workflows/ci.yml)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4)
![QuestPDF](https://img.shields.io/badge/QuestPDF-2024.10-1F4E79)
![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-green)

Uma alternativa em código ao Crystal Reports para gerar relatórios em PDF no .NET 8,
sem designer visual e sem runtime instalado na máquina do cliente. Os relatórios são
classes C# comuns: versionam no Git, passam em code review e têm teste automatizado.

O projeto tem três exemplos que cobrem os layouts que mais aparecem em sistemas de gestão:

| Relatório | O que demonstra |
|---|---|
| **Vendas por vendedor** | Relatório genérico em tabela, agrupamento com faixa de grupo, subtotal, total geral, zebra, paisagem, cabeçalho repetido em cada página e "Página X de Y" |
| **Curva ABC de produtos** | Regra de negócio (Pareto 80/95), quadro resumo por classe e gráfico de barras desenhado com os elementos do próprio QuestPDF |
| **Pedido de venda** | Documento com dados da empresa e do cliente, itens com desconto, quadro de totais e observações |

Os PDFs gerados pelo CI ficam disponíveis para download em cada execução, no artefato
**relatorios-de-exemplo** da aba [Actions](https://github.com/AdryannSilvaa/relatorios-pdf-csharp/actions).

## Como funciona

A ideia central é separar **cálculo** de **desenho**:

```
RelatorioTabular<T>  ──Calcular(dados)──▶  ResultadoRelatorio  ──▶  DocumentoTabular (PDF)
  colunas, formato,                         só texto formatado,  └─▶  ExportadorCsv  (CSV)
  agrupamento, totais                       grupos e totais
```

Um relatório é descrito uma vez, de forma declarativa:

```csharp
var relatorio = new RelatorioTabular<Venda>
{
    Titulo = "Vendas por vendedor",
    AgruparPor = v => v.Vendedor,
    RotuloGrupo = "Vendedor",
    Paisagem = true,
    Colunas =
    [
        new() { Titulo = "Data",  Valor = v => v.Data,  Formato = "dd/MM/yyyy" },
        new() { Titulo = "Cliente", Valor = v => v.Cliente, Largura = 3 },
        new() { Titulo = "Qtd.",  Valor = v => v.Quantidade, Total = Agregacao.Soma, Alinhamento = Alinhamento.Direita },
        new() { Titulo = "Total", Valor = v => v.Total, Formato = "N2", Total = Agregacao.Soma, Alinhamento = Alinhamento.Direita }
    ]
};

var resultado = relatorio.Calcular(vendas);              // regras puras, fáceis de testar
new DocumentoTabular(resultado).GerarPdf("vendas.pdf");  // PDF
ExportadorCsv.Salvar(resultado, "vendas.csv");           // CSV com ';' para o Excel
```

Agregações disponíveis no rodapé: `Soma`, `Media`, `Contagem`, `Minimo` e `Maximo`.
A formatação usa a cultura **pt-BR** por padrão (`1.234,50`, `dd/MM/yyyy`).

## Estrutura

```
src/
  Relatorios.Core/
    Definicao/        RelatorioTabular<T>, Coluna<T>, ResultadoRelatorio
    Analise/          CurvaAbc (classificação Pareto)
    Documentos/       Pedido, ItemPedido, Empresa, Cliente
    Renderizacao/     DocumentoTabular, DocumentoCurvaAbc, DocumentoPedido, Visual (estilo comum)
    Exportacao/       ExportadorCsv
  Relatorios.Exemplos/  console que gera os PDFs com dados fictícios e determinísticos
tests/
  Relatorios.Tests/   xUnit: agrupamento, totais, formatação, CSV, curva ABC, pedido e geração dos PDFs
```

## Executando

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
# testes
dotnet test tests/Relatorios.Tests

# gera os PDFs e o CSV em ./saida
dotnet run --project src/Relatorios.Exemplos -- saida
```

## Decisões técnicas

- **QuestPDF** em vez de Crystal Reports ou RDLC: layout em código fluente, roda em Linux e
  contêiner, sem dependência de instalação no cliente. A biblioteca é declarada com a licença
  *Community* (gratuita para pessoas físicas e empresas com faturamento anual abaixo de US$ 1 milhão;
  veja os [termos](https://www.questpdf.com/license/)).
- **Cálculo separado do desenho**: `ResultadoRelatorio` contém só strings já formatadas. Assim as regras
  (grupos, totais, formatação) são testadas sem abrir PDF, e o mesmo resultado alimenta PDF e CSV.
- **Curva ABC pelo acumulado anterior**: o item entra na classe A enquanto o acumulado *antes* dele
  for menor que 80%. Isso garante que o maior item seja sempre A, mesmo que sozinho passe do limite.
- **Gráfico sem imagem**: as barras são `Row` com larguras relativas, então o PDF continua leve e nítido
  em qualquer zoom.
- **Dados de exemplo com semente fixa**: os PDFs saem sempre iguais, o que facilita comparar mudanças de layout.

## Próximos passos

- Parâmetros de filtro impressos no cabeçalho (período, vendedor etc.)
- Quebra de página por grupo como opção
- Logotipo da empresa no pedido
- Endpoint ASP.NET Core que devolve o PDF (`Results.File(pdf, "application/pdf")`)

## Licença

[MIT](LICENSE)
