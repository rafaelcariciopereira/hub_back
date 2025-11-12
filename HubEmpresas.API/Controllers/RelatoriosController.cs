using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HubEmpresas.API.Controllers;

/// <summary>
/// Controller para relatórios e indicadores financeiros
/// Todos os cálculos são processados no backend
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RelatoriosController : ControllerBase
{
    private readonly RelatoriosService _service;

    public RelatoriosController(RelatoriosService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtém indicadores financeiros gerais
    /// Por padrão retorna dados do mês atual
    /// </summary>
    /// <param name="dataInicio">Data inicial do período (opcional)</param>
    /// <param name="dataFim">Data final do período (opcional)</param>
    /// <param name="categoriaId">Filtro por categoria (opcional)</param>
    /// <param name="contaId">Filtro por conta (opcional)</param>
    /// <param name="projetoId">Filtro por projeto (opcional)</param>
    /// <param name="clienteId">Filtro por cliente (opcional)</param>
    /// <param name="fornecedorId">Filtro por fornecedor (opcional)</param>
    /// <param name="status">Filtro por status (opcional)</param>
    /// <returns>Indicadores financeiros calculados</returns>
    [HttpGet("indicadores")]
    public async Task<ActionResult<IndicadoresFinanceirosDto>> GetIndicadores(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? categoriaId,
        [FromQuery] int? contaId,
        [FromQuery] int? projetoId,
        [FromQuery] int? clienteId,
        [FromQuery] int? fornecedorId,
        [FromQuery] string? status)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                CategoriaId = categoriaId,
                ContaId = contaId,
                ProjetoId = projetoId,
                ClienteId = clienteId,
                FornecedorId = fornecedorId,
                Status = status
            };

            var indicadores = await _service.ObterIndicadoresFinanceirosAsync(parametros);
            return Ok(indicadores);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter indicadores financeiros", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém receitas agrupadas por categoria com paginação
    /// </summary>
    [HttpGet("receitas-por-categoria")]
    public async Task<ActionResult<RelatorioResponseDto<ReceitaPorCategoriaDto>>> GetReceitasPorCategoria(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? categoriaId,
        [FromQuery] int? contaId,
        [FromQuery] int? projetoId,
        [FromQuery] int? clienteId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                CategoriaId = categoriaId,
                ContaId = contaId,
                ProjetoId = projetoId,
                ClienteId = clienteId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var resultado = await _service.ObterReceitasPorCategoriaAsync(parametros);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter receitas por categoria", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém despesas agrupadas por categoria com paginação
    /// </summary>
    [HttpGet("despesas-por-categoria")]
    public async Task<ActionResult<RelatorioResponseDto<DespesaPorCategoriaDto>>> GetDespesasPorCategoria(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? categoriaId,
        [FromQuery] int? contaId,
        [FromQuery] int? projetoId,
        [FromQuery] int? fornecedorId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                CategoriaId = categoriaId,
                ContaId = contaId,
                ProjetoId = projetoId,
                FornecedorId = fornecedorId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var resultado = await _service.ObterDespesasPorCategoriaAsync(parametros);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter despesas por categoria", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém receitas agrupadas por cliente com paginação
    /// </summary>
    [HttpGet("receitas-por-cliente")]
    public async Task<ActionResult<RelatorioResponseDto<ReceitaPorClienteDto>>> GetReceitasPorCliente(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? categoriaId,
        [FromQuery] int? contaId,
        [FromQuery] int? projetoId,
        [FromQuery] int? clienteId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                CategoriaId = categoriaId,
                ContaId = contaId,
                ProjetoId = projetoId,
                ClienteId = clienteId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var resultado = await _service.ObterReceitasPorClienteAsync(parametros);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter receitas por cliente", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém despesas agrupadas por fornecedor com paginação
    /// </summary>
    [HttpGet("despesas-por-fornecedor")]
    public async Task<ActionResult<RelatorioResponseDto<DespesaPorFornecedorDto>>> GetDespesasPorFornecedor(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? categoriaId,
        [FromQuery] int? contaId,
        [FromQuery] int? projetoId,
        [FromQuery] int? fornecedorId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                CategoriaId = categoriaId,
                ContaId = contaId,
                ProjetoId = projetoId,
                FornecedorId = fornecedorId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var resultado = await _service.ObterDespesasPorFornecedorAsync(parametros);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter despesas por fornecedor", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém fluxo de caixa agrupado por conta
    /// </summary>
    [HttpGet("fluxo-caixa-por-conta")]
    public async Task<ActionResult<RelatorioResponseDto<FluxoCaixaPorContaDto>>> GetFluxoCaixaPorConta(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? contaId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                ContaId = contaId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var resultado = await _service.ObterFluxoCaixaPorContaAsync(parametros);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter fluxo de caixa por conta", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém resultados financeiros agrupados por projeto
    /// </summary>
    [HttpGet("resultados-por-projeto")]
    public async Task<ActionResult<RelatorioResponseDto<ResultadoPorProjetoDto>>> GetResultadosPorProjeto(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? projetoId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                ProjetoId = projetoId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var resultado = await _service.ObterResultadosPorProjetoAsync(parametros);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao obter resultados por projeto", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtém relatório completo com todos os indicadores e análises
    /// Este endpoint retorna um dashboard completo com todos os dados
    /// </summary>
    [HttpGet("completo")]
    public async Task<ActionResult<RelatorioCompletoDto>> GetRelatorioCompleto(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? categoriaId,
        [FromQuery] int? contaId,
        [FromQuery] int? projetoId,
        [FromQuery] int? clienteId,
        [FromQuery] int? fornecedorId,
        [FromQuery] string? status)
    {
        try
        {
            var parametros = new RelatorioParametrosDto
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                CategoriaId = categoriaId,
                ContaId = contaId,
                ProjetoId = projetoId,
                ClienteId = clienteId,
                FornecedorId = fornecedorId,
                Status = status
            };
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine("PARAMETROS GERADOS:" + parametros);
            Console.ResetColor();

            var relatorio = await _service.ObterRelatorioCompletoAsync(parametros);
            return Ok(relatorio);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Erro ao gerar relatório completo", error = ex.Message, stack = ex.StackTrace });
            
        }
    }
}
