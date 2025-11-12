namespace HubEmpresas.Application.DTOs;

/// <summary>
/// DTO para parâmetros de consulta de relatórios
/// </summary>
public class RelatorioParametrosDto
{
    /// <summary>
    /// Data inicial do período (opcional, padrão: primeiro dia do mês atual)
    /// </summary>
    public DateTime? DataInicio { get; set; }

    /// <summary>
    /// Data final do período (opcional, padrão: último dia do mês atual)
    /// </summary>
    public DateTime? DataFim { get; set; }

    /// <summary>
    /// Número da página (padrão: 1)
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Tamanho da página (padrão: 50)
    /// </summary>
    public int PageSize { get; set; } = 50;

    /// <summary>
    /// Filtro por categoria (opcional)
    /// </summary>
    public int? CategoriaId { get; set; }

    /// <summary>
    /// Filtro por conta (opcional)
    /// </summary>
    public int? ContaId { get; set; }

    /// <summary>
    /// Filtro por projeto (opcional)
    /// </summary>
    public int? ProjetoId { get; set; }

    /// <summary>
    /// Filtro por cliente (opcional)
    /// </summary>
    public int? ClienteId { get; set; }

    /// <summary>
    /// Filtro por fornecedor (opcional)
    /// </summary>
    public int? FornecedorId { get; set; }

    /// <summary>
    /// Filtro por status (opcional)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// DTO para indicadores financeiros calculados
/// </summary>
public class IndicadoresFinanceirosDto
{
    /// <summary>
    /// Período analisado
    /// </summary>
    public PeriodoDto Periodo { get; set; } = new();

    /// <summary>
    /// Total de receitas brutas no período
    /// </summary>
    public decimal ReceitaTotalBruta { get; set; }

    /// <summary>
    /// Total de receitas líquidas no período
    /// </summary>
    public decimal ReceitaTotalLiquida { get; set; }

    /// <summary>
    /// Total de impostos retidos nas receitas
    /// </summary>
    public decimal ImpostosReceitaTotal { get; set; }

    /// <summary>
    /// Total de taxas nas receitas
    /// </summary>
    public decimal TaxasReceitaTotal { get; set; }

    /// <summary>
    /// Total de despesas brutas no período
    /// </summary>
    public decimal DespesaTotalBruta { get; set; }

    /// <summary>
    /// Total de despesas líquidas no período
    /// </summary>
    public decimal DespesaTotalLiquida { get; set; }

    /// <summary>
    /// Total de impostos inclusos nas despesas
    /// </summary>
    public decimal ImpostosDespesaTotal { get; set; }

    /// <summary>
    /// Lucro bruto (Receita Bruta - Despesa Bruta)
    /// </summary>
    public decimal LucroBruto { get; set; }

    /// <summary>
    /// Lucro líquido (Receita Líquida - Despesa Líquida)
    /// </summary>
    public decimal LucroLiquido { get; set; }

    /// <summary>
    /// Margem bruta (Lucro Bruto / Receita Bruta * 100)
    /// </summary>
    public decimal MargemBruta { get; set; }

    /// <summary>
    /// Margem líquida (Lucro Líquido / Receita Líquida * 100)
    /// </summary>
    public decimal MargemLiquida { get; set; }

    /// <summary>
    /// Total de receitas recebidas
    /// </summary>
    public decimal ReceitasRecebidas { get; set; }

    /// <summary>
    /// Total de receitas pendentes
    /// </summary>
    public decimal ReceitasPendentes { get; set; }

    /// <summary>
    /// Total de despesas pagas
    /// </summary>
    public decimal DespesasPagas { get; set; }

    /// <summary>
    /// Total de despesas pendentes
    /// </summary>
    public decimal DespesasPendentes { get; set; }

    /// <summary>
    /// Quantidade de receitas no período
    /// </summary>
    public int QuantidadeReceitas { get; set; }

    /// <summary>
    /// Quantidade de despesas no período
    /// </summary>
    public int QuantidadeDespesas { get; set; }
}

/// <summary>
/// DTO para período de análise
/// </summary>
public class PeriodoDto
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int DiasNoPeríodo { get; set; }
}

/// <summary>
/// DTO para receitas agrupadas por categoria
/// </summary>
public class ReceitaPorCategoriaDto
{
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
    public decimal ValorBruto { get; set; }
    public decimal ValorLiquido { get; set; }
    public int Quantidade { get; set; }
    public decimal PercentualDoTotal { get; set; }
}

/// <summary>
/// DTO para despesas agrupadas por categoria
/// </summary>
public class DespesaPorCategoriaDto
{
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
    public decimal ValorBruto { get; set; }
    public decimal ValorLiquido { get; set; }
    public int Quantidade { get; set; }
    public decimal PercentualDoTotal { get; set; }
}

/// <summary>
/// DTO para receitas agrupadas por cliente
/// </summary>
public class ReceitaPorClienteDto
{
    public int? ClienteId { get; set; }
    public string ClienteNome { get; set; } = "Sem Cliente";
    public decimal ValorBruto { get; set; }
    public decimal ValorLiquido { get; set; }
    public int Quantidade { get; set; }
    public decimal PercentualDoTotal { get; set; }
}

/// <summary>
/// DTO para despesas agrupadas por fornecedor
/// </summary>
public class DespesaPorFornecedorDto
{
    public int? FornecedorId { get; set; }
    public string FornecedorNome { get; set; } = "Sem Fornecedor";
    public decimal ValorBruto { get; set; }
    public decimal ValorLiquido { get; set; }
    public int Quantidade { get; set; }
    public decimal PercentualDoTotal { get; set; }
}

/// <summary>
/// DTO para fluxo de caixa por conta
/// </summary>
public class FluxoCaixaPorContaDto
{
    public int ContaId { get; set; }
    public string ContaNome { get; set; } = string.Empty;
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal Saldo { get; set; }
}

/// <summary>
/// DTO para resultados por projeto
/// </summary>
public class ResultadoPorProjetoDto
{
    public int? ProjetoId { get; set; }
    public string ProjetoNome { get; set; } = "Sem Projeto";
    public decimal TotalReceitas { get; set; }
    public decimal TotalDespesas { get; set; }
    public decimal Lucro { get; set; }
    public decimal MargemLucro { get; set; }
    public int QuantidadeReceitas { get; set; }
    public int QuantidadeDespesas { get; set; }
}

/// <summary>
/// DTO para resposta paginada de relatórios
/// </summary>
public class RelatorioResponseDto<T>
{
    /// <summary>
    /// Dados da página atual
    /// </summary>
    public List<T> Dados { get; set; } = new();

    /// <summary>
    /// Página atual
    /// </summary>
    public int PaginaAtual { get; set; }

    /// <summary>
    /// Tamanho da página
    /// </summary>
    public int TamanhoPagina { get; set; }

    /// <summary>
    /// Total de registros (sem paginação)
    /// </summary>
    public int TotalRegistros { get; set; }

    /// <summary>
    /// Total de páginas
    /// </summary>
    public int TotalPaginas { get; set; }

    /// <summary>
    /// Indica se há página anterior
    /// </summary>
    public bool TemPaginaAnterior => PaginaAtual > 1;

    /// <summary>
    /// Indica se há próxima página
    /// </summary>
    public bool TemProximaPagina => PaginaAtual < TotalPaginas;
}

/// <summary>
/// DTO para relatório completo com indicadores
/// </summary>
public class RelatorioCompletoDto
{
    /// <summary>
    /// Indicadores financeiros gerais
    /// </summary>
    public IndicadoresFinanceirosDto Indicadores { get; set; } = new();

    /// <summary>
    /// Receitas por categoria
    /// </summary>
    public List<ReceitaPorCategoriaDto> ReceitasPorCategoria { get; set; } = new();

    /// <summary>
    /// Despesas por categoria
    /// </summary>
    public List<DespesaPorCategoriaDto> DespesasPorCategoria { get; set; } = new();

    /// <summary>
    /// Fluxo de caixa por conta
    /// </summary>
    public List<FluxoCaixaPorContaDto> FluxoCaixaPorConta { get; set; } = new();

    /// <summary>
    /// Receitas por cliente (top 10)
    /// </summary>
    public List<ReceitaPorClienteDto> TopClientesPorReceita { get; set; } = new();

    /// <summary>
    /// Despesas por fornecedor (top 10)
    /// </summary>
    public List<DespesaPorFornecedorDto> TopFornecedoresPorDespesa { get; set; } = new();

    /// <summary>
    /// Resultados por projeto
    /// </summary>
    public List<ResultadoPorProjetoDto> ResultadosPorProjeto { get; set; } = new();
}
