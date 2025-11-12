using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;
using System.Runtime.ConstrainedExecution;

namespace HubEmpresas.Application.Services;

/// <summary>
/// Serviço para geração de relatórios e cálculo de indicadores financeiros
/// Todos os cálculos são processados no backend
/// </summary>
public class RelatoriosService
{
    private readonly IUnitOfWork _unitOfWork;

    public RelatoriosService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Obtém os parâmetros com valores padrão (mês atual)
    /// </summary>
    private RelatorioParametrosDto NormalizarParametros(RelatorioParametrosDto? parametros)
    {
        parametros ??= new RelatorioParametrosDto();

        // Se não informou datas, usa o mês atual
        if (!parametros.DataInicio.HasValue || !parametros.DataFim.HasValue)
        {
            var hoje = DateTime.Today;
            parametros.DataInicio = new DateTime(hoje.Year, hoje.Month, 1);
            parametros.DataFim = parametros.DataInicio.Value.AddMonths(1).AddDays(-1);
        }

        // Validação de paginação
        if (parametros.Page < 1) parametros.Page = 1;
        if (parametros.PageSize < 1) parametros.PageSize = 50;
        if (parametros.PageSize > 1000) parametros.PageSize = 1000; // Limite máximo

        return parametros;
    }

    /// <summary>
    /// Calcula todos os indicadores financeiros do período
    /// </summary>
    public async Task<IndicadoresFinanceirosDto> ObterIndicadoresFinanceirosAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        // Buscar receitas do período com filtros aplicados no banco
        var receitasQuery = (await _unitOfWork.Receitas.FindAsync(r =>
            r.Data >= parametros.DataInicio!.Value &&
            r.Data <= parametros.DataFim!.Value &&
            (!parametros.CategoriaId.HasValue || r.CategoriaId == parametros.CategoriaId) &&
            (!parametros.ContaId.HasValue || r.ContaId == parametros.ContaId) &&
            (!parametros.ProjetoId.HasValue || r.ProjetoId == parametros.ProjetoId) &&
            (!parametros.ClienteId.HasValue || r.ClienteId == parametros.ClienteId) &&
            (string.IsNullOrEmpty(parametros.Status) || r.Status == parametros.Status)
        )).ToList();

        var despesasQuery = (await _unitOfWork.Despesas.FindAsync(d =>
            d.Data >= parametros.DataInicio!.Value &&
            d.Data <= parametros.DataFim!.Value &&
            (!parametros.CategoriaId.HasValue || d.CategoriaId == parametros.CategoriaId) &&
            (!parametros.ContaId.HasValue || d.ContaId == parametros.ContaId) &&
            (!parametros.ProjetoId.HasValue || d.ProjetoId == parametros.ProjetoId) &&
            (!parametros.FornecedorId.HasValue || d.FornecedorId == parametros.FornecedorId) &&
            (string.IsNullOrEmpty(parametros.Status) || d.Status == parametros.Status)
        )).ToList();

        // TODOS OS CÁLCULOS FEITOS NO BACKEND
        var receitaTotalBruta = receitasQuery.Sum(r => r.ValorBruto);
        var receitaTotalLiquida = receitasQuery.Sum(r => r.ValorLiquido);
        var impostosReceitaTotal = receitasQuery.Sum(r => r.ImpostosRetidos);
        var taxasReceitaTotal = receitasQuery.Sum(r => r.Taxas);

        var despesaTotalBruta = despesasQuery.Sum(d => d.ValorBruto);
        var despesaTotalLiquida = despesasQuery.Sum(d => d.ValorLiquido);
        var impostosDespesaTotal = despesasQuery.Sum(d => d.ImpostosInclusos);

        var lucroBruto = receitaTotalBruta - despesaTotalBruta;
        var lucroLiquido = receitaTotalLiquida - despesaTotalLiquida;

        // Cálculo de margens (evitar divisão por zero)
        var margemBruta = receitaTotalBruta > 0 ? (lucroBruto / receitaTotalBruta) * 100 : 0;
        var margemLiquida = receitaTotalLiquida > 0 ? (lucroLiquido / receitaTotalLiquida) * 100 : 0;

        // Receitas por status
        var receitasRecebidas = receitasQuery.Where(r => r.Status == "Recebido").Sum(r => r.ValorLiquido);
        var receitasPendentes = receitasQuery.Where(r => r.Status == "Pendente").Sum(r => r.ValorLiquido);

        // Despesas por status
        var despesasPagas = despesasQuery.Where(d => d.Status == "Pago").Sum(d => d.ValorLiquido);
        var despesasPendentes = despesasQuery.Where(d => d.Status == "Pendente").Sum(d => d.ValorLiquido);

        var diasNoPeriodo = (parametros.DataFim!.Value - parametros.DataInicio!.Value).Days + 1;

        return new IndicadoresFinanceirosDto
        {
            Periodo = new PeriodoDto
            {
                DataInicio = parametros.DataInicio.Value,
                DataFim = parametros.DataFim.Value,
                DiasNoPeríodo = diasNoPeriodo
            },
            ReceitaTotalBruta = receitaTotalBruta,
            ReceitaTotalLiquida = receitaTotalLiquida,
            ImpostosReceitaTotal = impostosReceitaTotal,
            TaxasReceitaTotal = taxasReceitaTotal,
            DespesaTotalBruta = despesaTotalBruta,
            DespesaTotalLiquida = despesaTotalLiquida,
            ImpostosDespesaTotal = impostosDespesaTotal,
            LucroBruto = lucroBruto,
            LucroLiquido = lucroLiquido,
            MargemBruta = Math.Round(margemBruta, 2),
            MargemLiquida = Math.Round(margemLiquida, 2),
            ReceitasRecebidas = receitasRecebidas,
            ReceitasPendentes = receitasPendentes,
            DespesasPagas = despesasPagas,
            DespesasPendentes = despesasPendentes,
            QuantidadeReceitas = receitasQuery.Count,
            QuantidadeDespesas = despesasQuery.Count
        };
    }

    /// <summary>
    /// Obtém receitas agrupadas por categoria com paginação
    /// </summary>
    public async Task<RelatorioResponseDto<ReceitaPorCategoriaDto>> ObterReceitasPorCategoriaAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        // Buscar receitas e categorias com JOIN no banco
        var receitas = (await _unitOfWork.Receitas.FindAsync(r =>
            r.Data >= parametros.DataInicio!.Value &&
            r.Data <= parametros.DataFim!.Value &&
            (!parametros.CategoriaId.HasValue || r.CategoriaId == parametros.CategoriaId) &&
            (!parametros.ContaId.HasValue || r.ContaId == parametros.ContaId) &&
            (!parametros.ProjetoId.HasValue || r.ProjetoId == parametros.ProjetoId) &&
            (!parametros.ClienteId.HasValue || r.ClienteId == parametros.ClienteId) &&
            (string.IsNullOrEmpty(parametros.Status) || r.Status == parametros.Status)
        )).ToList();

        var categorias = (await _unitOfWork.Categorias.GetAllAsync()).ToList();

        // Agrupamento e cálculos no backend
        var receitasPorCategoria = receitas
            .GroupBy(r => r.CategoriaId)
            .Select(g =>
            {
                var categoria = categorias.FirstOrDefault(c => c.Id == g.Key);
                var valorBruto = g.Sum(r => r.ValorBruto);
                var valorLiquido = g.Sum(r => r.ValorLiquido);
                var totalGeral = receitas.Sum(r => r.ValorBruto);
                var percentual = totalGeral > 0 ? (valorBruto / totalGeral) * 100 : 0;

                return new ReceitaPorCategoriaDto
                {
                    CategoriaId = g.Key,
                    CategoriaNome = categoria?.Nome ?? "Categoria Desconhecida",
                    ValorBruto = valorBruto,
                    ValorLiquido = valorLiquido,
                    Quantidade = g.Count(),
                    PercentualDoTotal = Math.Round(percentual, 2)
                };
            })
            .OrderByDescending(r => r.ValorBruto)
            .ToList();

        // Aplicar paginação
        var totalRegistros = receitasPorCategoria.Count;
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)parametros.PageSize);
        var dadosPaginados = receitasPorCategoria
            .Skip((parametros.Page - 1) * parametros.PageSize)
            .Take(parametros.PageSize)
            .ToList();

        return new RelatorioResponseDto<ReceitaPorCategoriaDto>
        {
            Dados = dadosPaginados,
            PaginaAtual = parametros.Page,
            TamanhoPagina = parametros.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas
        };
    }

    /// <summary>
    /// Obtém despesas agrupadas por categoria com paginação
    /// </summary>
    public async Task<RelatorioResponseDto<DespesaPorCategoriaDto>> ObterDespesasPorCategoriaAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        var despesas = (await _unitOfWork.Despesas.FindAsync(d =>
            d.Data >= parametros.DataInicio!.Value &&
            d.Data <= parametros.DataFim!.Value &&
            (!parametros.CategoriaId.HasValue || d.CategoriaId == parametros.CategoriaId) &&
            (!parametros.ContaId.HasValue || d.ContaId == parametros.ContaId) &&
            (!parametros.ProjetoId.HasValue || d.ProjetoId == parametros.ProjetoId) &&
            (!parametros.FornecedorId.HasValue || d.FornecedorId == parametros.FornecedorId) &&
            (string.IsNullOrEmpty(parametros.Status) || d.Status == parametros.Status)
        )).ToList();

        var categorias = (await _unitOfWork.Categorias.GetAllAsync()).ToList();

        var despesasPorCategoria = despesas
            .GroupBy(d => d.CategoriaId)
            .Select(g =>
            {
                var categoria = categorias.FirstOrDefault(c => c.Id == g.Key);
                var valorBruto = g.Sum(d => d.ValorBruto);
                var valorLiquido = g.Sum(d => d.ValorLiquido);
                var totalGeral = despesas.Sum(d => d.ValorBruto);
                var percentual = totalGeral > 0 ? (valorBruto / totalGeral) * 100 : 0;

                return new DespesaPorCategoriaDto
                {
                    CategoriaId = g.Key,
                    CategoriaNome = categoria?.Nome ?? "Categoria Desconhecida",
                    ValorBruto = valorBruto,
                    ValorLiquido = valorLiquido,
                    Quantidade = g.Count(),
                    PercentualDoTotal = Math.Round(percentual, 2)
                };
            })
            .OrderByDescending(d => d.ValorBruto)
            .ToList();

        var totalRegistros = despesasPorCategoria.Count;
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)parametros.PageSize);
        var dadosPaginados = despesasPorCategoria
            .Skip((parametros.Page - 1) * parametros.PageSize)
            .Take(parametros.PageSize)
            .ToList();

        return new RelatorioResponseDto<DespesaPorCategoriaDto>
        {
            Dados = dadosPaginados,
            PaginaAtual = parametros.Page,
            TamanhoPagina = parametros.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas
        };
    }

    /// <summary>
    /// Obtém receitas agrupadas por cliente com paginação
    /// </summary>
    public async Task<RelatorioResponseDto<ReceitaPorClienteDto>> ObterReceitasPorClienteAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        var receitas = (await _unitOfWork.Receitas.FindAsync(r =>
            r.Data >= parametros.DataInicio!.Value &&
            r.Data <= parametros.DataFim!.Value &&
            (!parametros.CategoriaId.HasValue || r.CategoriaId == parametros.CategoriaId) &&
            (!parametros.ContaId.HasValue || r.ContaId == parametros.ContaId) &&
            (!parametros.ProjetoId.HasValue || r.ProjetoId == parametros.ProjetoId) &&
            (!parametros.ClienteId.HasValue || r.ClienteId == parametros.ClienteId) &&
            (string.IsNullOrEmpty(parametros.Status) || r.Status == parametros.Status)
        )).ToList();

        var clientes = (await _unitOfWork.Clientes.GetAllAsync()).ToList();

        var receitasPorCliente = receitas
            .GroupBy(r => r.ClienteId)
            .Select(g =>
            {
                var cliente = g.Key.HasValue ? clientes.FirstOrDefault(c => c.Id == g.Key.Value) : null;
                var valorBruto = g.Sum(r => r.ValorBruto);
                var valorLiquido = g.Sum(r => r.ValorLiquido);
                var totalGeral = receitas.Sum(r => r.ValorBruto);
                var percentual = totalGeral > 0 ? (valorBruto / totalGeral) * 100 : 0;

                return new ReceitaPorClienteDto
                {
                    ClienteId = g.Key,
                    ClienteNome = cliente?.Nome ?? "Sem Cliente",
                    ValorBruto = valorBruto,
                    ValorLiquido = valorLiquido,
                    Quantidade = g.Count(),
                    PercentualDoTotal = Math.Round(percentual, 2)
                };
            })
            .OrderByDescending(r => r.ValorBruto)
            .ToList();

        var totalRegistros = receitasPorCliente.Count;
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)parametros.PageSize);
        var dadosPaginados = receitasPorCliente
            .Skip((parametros.Page - 1) * parametros.PageSize)
            .Take(parametros.PageSize)
            .ToList();

        return new RelatorioResponseDto<ReceitaPorClienteDto>
        {
            Dados = dadosPaginados,
            PaginaAtual = parametros.Page,
            TamanhoPagina = parametros.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas
        };
    }

    /// <summary>
    /// Obtém despesas agrupadas por fornecedor com paginação
    /// </summary>
    public async Task<RelatorioResponseDto<DespesaPorFornecedorDto>> ObterDespesasPorFornecedorAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        var despesas = (await _unitOfWork.Despesas.FindAsync(d =>
            d.Data >= parametros.DataInicio!.Value &&
            d.Data <= parametros.DataFim!.Value &&
            (!parametros.CategoriaId.HasValue || d.CategoriaId == parametros.CategoriaId) &&
            (!parametros.ContaId.HasValue || d.ContaId == parametros.ContaId) &&
            (!parametros.ProjetoId.HasValue || d.ProjetoId == parametros.ProjetoId) &&
            (!parametros.FornecedorId.HasValue || d.FornecedorId == parametros.FornecedorId) &&
            (string.IsNullOrEmpty(parametros.Status) || d.Status == parametros.Status)
        )).ToList();

        var fornecedores = (await _unitOfWork.Fornecedores.GetAllAsync()).ToList();

        var despesasPorFornecedor = despesas
            .GroupBy(d => d.FornecedorId)
            .Select(g =>
            {
                var fornecedor = g.Key.HasValue ? fornecedores.FirstOrDefault(f => f.Id == g.Key.Value) : null;
                var valorBruto = g.Sum(d => d.ValorBruto);
                var valorLiquido = g.Sum(d => d.ValorLiquido);
                var totalGeral = despesas.Sum(d => d.ValorBruto);
                var percentual = totalGeral > 0 ? (valorBruto / totalGeral) * 100 : 0;

                return new DespesaPorFornecedorDto
                {
                    FornecedorId = g.Key,
                    FornecedorNome = fornecedor?.Nome ?? "Sem Fornecedor",
                    ValorBruto = valorBruto,
                    ValorLiquido = valorLiquido,
                    Quantidade = g.Count(),
                    PercentualDoTotal = Math.Round(percentual, 2)
                };
            })
            .OrderByDescending(d => d.ValorBruto)
            .ToList();

        var totalRegistros = despesasPorFornecedor.Count;
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)parametros.PageSize);
        var dadosPaginados = despesasPorFornecedor
            .Skip((parametros.Page - 1) * parametros.PageSize)
            .Take(parametros.PageSize)
            .ToList();

        return new RelatorioResponseDto<DespesaPorFornecedorDto>
        {
            Dados = dadosPaginados,
            PaginaAtual = parametros.Page,
            TamanhoPagina = parametros.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas
        };
    }

    /// <summary>
    /// Obtém fluxo de caixa agrupado por conta
    /// </summary>
    public async Task<RelatorioResponseDto<FluxoCaixaPorContaDto>> ObterFluxoCaixaPorContaAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        var receitas = (await _unitOfWork.Receitas.FindAsync(r =>
            r.Data >= parametros.DataInicio!.Value &&
            r.Data <= parametros.DataFim!.Value &&
            (!parametros.ContaId.HasValue || r.ContaId == parametros.ContaId) &&
            (string.IsNullOrEmpty(parametros.Status) || r.Status == parametros.Status)
        )).ToList();

        var despesas = (await _unitOfWork.Despesas.FindAsync(d =>
            d.Data >= parametros.DataInicio!.Value &&
            d.Data <= parametros.DataFim!.Value &&
            (!parametros.ContaId.HasValue || d.ContaId == parametros.ContaId) &&
            (string.IsNullOrEmpty(parametros.Status) || d.Status == parametros.Status)
        )).ToList();

        var contas = (await _unitOfWork.Contas.GetAllAsync()).ToList();

        // Agrupar receitas por conta
        var receitasPorConta = receitas
            .GroupBy(r => r.ContaId)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.ValorLiquido));

        // Agrupar despesas por conta
        var despesasPorConta = despesas
            .GroupBy(d => d.ContaId)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.ValorLiquido));

        // Obter todas as contas envolvidas
        var contasIds = receitasPorConta.Keys.Union(despesasPorConta.Keys).Distinct();

        var fluxoCaixa = contasIds.Select(contaId =>
        {
            var conta = contas.FirstOrDefault(c => c.Id == contaId);
            var totalReceitas = receitasPorConta.GetValueOrDefault(contaId, 0);
            var totalDespesas = despesasPorConta.GetValueOrDefault(contaId, 0);

            return new FluxoCaixaPorContaDto
            {
                ContaId = contaId,
                ContaNome = conta?.Nome ?? "Conta Desconhecida",
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Saldo = totalReceitas - totalDespesas
            };
        })
        .OrderByDescending(f => f.Saldo)
        .ToList();

        var totalRegistros = fluxoCaixa.Count;
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)parametros.PageSize);
        var dadosPaginados = fluxoCaixa
            .Skip((parametros.Page - 1) * parametros.PageSize)
            .Take(parametros.PageSize)
            .ToList();

        return new RelatorioResponseDto<FluxoCaixaPorContaDto>
        {
            Dados = dadosPaginados,
            PaginaAtual = parametros.Page,
            TamanhoPagina = parametros.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas
        };
    }

    /// <summary>
    /// Obtém resultados agrupados por projeto
    /// </summary>
    public async Task<RelatorioResponseDto<ResultadoPorProjetoDto>> ObterResultadosPorProjetoAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        var receitas = (await _unitOfWork.Receitas.FindAsync(r =>
            r.Data >= parametros.DataInicio!.Value &&
            r.Data <= parametros.DataFim!.Value &&
            (!parametros.ProjetoId.HasValue || r.ProjetoId == parametros.ProjetoId) &&
            (string.IsNullOrEmpty(parametros.Status) || r.Status == parametros.Status)
        )).ToList();

        var despesas = (await _unitOfWork.Despesas.FindAsync(d =>
            d.Data >= parametros.DataInicio!.Value &&
            d.Data <= parametros.DataFim!.Value &&
            (!parametros.ProjetoId.HasValue || d.ProjetoId == parametros.ProjetoId) &&
            (string.IsNullOrEmpty(parametros.Status) || d.Status == parametros.Status)
        )).ToList();

        var projetos = (await _unitOfWork.Projetos.GetAllAsync()).ToList();

        var receitasPorProjeto = receitas
            .GroupBy(r => r.ProjetoId ?? 0) // usa 0 como chave padrão
            .ToDictionary(
                g => g.Key,
                g => new { Total = g.Sum(r => r.ValorLiquido), Quantidade = g.Count() }
            );

        // Agrupar despesas por projeto (tratando null)
        var despesasPorProjeto = despesas
            .GroupBy(d => d.ProjetoId ?? 0)
            .ToDictionary(
                g => g.Key,
                g => new { Total = g.Sum(d => d.ValorLiquido), Quantidade = g.Count() }
            );

        // Obter todos os projetos envolvidos
        var projetosIds = receitasPorProjeto.Keys.Union(despesasPorProjeto.Keys).Distinct();

        var resultadosProjetos = projetosIds.Select(projetoId =>
        {
            var projeto = projetoId > 0 ? projetos.FirstOrDefault(p => p.Id == projetoId) : null;
            var totalReceitas = receitasPorProjeto.GetValueOrDefault(projetoId)?.Total ?? 0;
            var totalDespesas = despesasPorProjeto.GetValueOrDefault(projetoId)?.Total ?? 0;
            var quantidadeReceitas = receitasPorProjeto.GetValueOrDefault(projetoId)?.Quantidade ?? 0;
            var quantidadeDespesas = despesasPorProjeto.GetValueOrDefault(projetoId)?.Quantidade ?? 0;
            var lucro = totalReceitas - totalDespesas;
            var margemLucro = totalReceitas > 0 ? (lucro / totalReceitas) * 100 : 0;

            return new ResultadoPorProjetoDto
            {
                ProjetoId = projetoId,
                ProjetoNome = projeto?.Nome ?? "Sem Projeto",
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Lucro = lucro,
                MargemLucro = Math.Round(margemLucro, 2),
                QuantidadeReceitas = quantidadeReceitas,
                QuantidadeDespesas = quantidadeDespesas
            };
        })
        .OrderByDescending(r => r.Lucro)
        .ToList();

        var totalRegistros = resultadosProjetos.Count;
        var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)parametros.PageSize);
        var dadosPaginados = resultadosProjetos
            .Skip((parametros.Page - 1) * parametros.PageSize)
            .Take(parametros.PageSize)
            .ToList();

        return new RelatorioResponseDto<ResultadoPorProjetoDto>
        {
            Dados = dadosPaginados,
            PaginaAtual = parametros.Page,
            TamanhoPagina = parametros.PageSize,
            TotalRegistros = totalRegistros,
            TotalPaginas = totalPaginas
        };
    }

    /// <summary>
    /// Obtém relatório completo com todos os indicadores e análises
    /// </summary>
    public async Task<RelatorioCompletoDto> ObterRelatorioCompletoAsync(RelatorioParametrosDto? parametros = null)
    {
        parametros = NormalizarParametros(parametros);

        var indicadores = await ObterIndicadoresFinanceirosAsync(parametros);
        var receitasCategoria = await ObterReceitasPorCategoriaAsync(new RelatorioParametrosDto
        {
            DataInicio = parametros.DataInicio,
            DataFim = parametros.DataFim,
            Page = 1,
            PageSize = 1000
        });
        var despesasCategoria = await ObterDespesasPorCategoriaAsync(new RelatorioParametrosDto
        {
            DataInicio = parametros.DataInicio,
            DataFim = parametros.DataFim,
            Page = 1,
            PageSize = 1000
        });
        var fluxoCaixa = await ObterFluxoCaixaPorContaAsync(new RelatorioParametrosDto
        {
            DataInicio = parametros.DataInicio,
            DataFim = parametros.DataFim,
            Page = 1,
            PageSize = 1000
        });
        var receitasCliente = await ObterReceitasPorClienteAsync(new RelatorioParametrosDto
        {
            DataInicio = parametros.DataInicio,
            DataFim = parametros.DataFim,
            Page = 1,
            PageSize = 10
        });
        var despesasFornecedor = await ObterDespesasPorFornecedorAsync(new RelatorioParametrosDto
        {
            DataInicio = parametros.DataInicio,
            DataFim = parametros.DataFim,
            Page = 1,
            PageSize = 10
        });
        var resultadosProjeto = await ObterResultadosPorProjetoAsync(new RelatorioParametrosDto
        {
            DataInicio = parametros.DataInicio,
            DataFim = parametros.DataFim,
            Page = 1,
            PageSize = 1000
        });

        return new RelatorioCompletoDto
        {
            Indicadores = indicadores,
            ReceitasPorCategoria = receitasCategoria.Dados,
            DespesasPorCategoria = despesasCategoria.Dados,
            FluxoCaixaPorConta = fluxoCaixa.Dados,
            TopClientesPorReceita = receitasCliente.Dados,
            TopFornecedoresPorDespesa = despesasFornecedor.Dados,
            ResultadosPorProjeto = resultadosProjeto.Dados
        };
    }
}
