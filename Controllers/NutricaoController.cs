using Bodylab.Models.DTOs;
using BodyLab.Models.DTOs;
using BodyLab.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BodyLab.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NutricaoController : ControllerBase
{
    private readonly ICalculadoraNutricionalService _calculadoraService;
    private readonly IGeradorDietaService _geradorDietaService;
    private readonly ILogger<NutricaoController> _logger;

    public NutricaoController(
        ICalculadoraNutricionalService calculadoraService,
        ILogger<NutricaoController> logger,
        IGeradorDietaService geradorDietaService)
    {
        _calculadoraService = calculadoraService;
        _logger = logger;
        _geradorDietaService = geradorDietaService;
    }

    /// <summary>
    /// Calcular TMB, TDEE e Macronutrientes
    /// </summary>
    [HttpPost("calculate")]
    public ActionResult<ResultadoNutricional> Calcular([FromBody] EntradaNutricionalUsuario entradaUsuario)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Calculando nutrição para usuário: {Gender}, {Age} anos, {Weight}kg",
                entradaUsuario.Genero, entradaUsuario.Idade, entradaUsuario.Peso);

            var result = _calculadoraService.Calcular(entradaUsuario);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao calcular nutrição");
            return StatusCode(500, new { message = "Erro ao processar cálculo" });
        }
    }

    /// <summary>
    /// Health check
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            service = "BodyLab Nutrition API"
        });
    }

    /// <summary>
    /// Gerar plano alimentar completo
    /// </summary>
    [HttpPost("gerar-dieta")]
    public ActionResult<PlanoAlimentar> GerarDieta([FromBody] GerarDietaRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Gerando dieta para {RefeicoesDia} refeições, estratégia {Estrategia}",
                request.EntradaUsuario.RefeicoesDia, request.EntradaUsuario.Estrategia);

            var dieta = _geradorDietaService.GerarDieta(request.EntradaUsuario, request.Calculo);

            return Ok(dieta);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar dieta");
            return StatusCode(500, new { message = "Erro ao gerar dieta" });
        }
    }

    /// <summary>
    /// Editar quantidade de alimento e recalcular automaticamente
    /// </summary>
    [HttpPost("editar-alimento")]
    public ActionResult<PlanoAlimentar> EditarAlimento([FromBody] EditarAlimentoRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Editando alimento {AlimentoId} da refeição {RefeicaoId}",
                request.AlimentoId, request.RefeicaoId);

            var planoAtualizado = _geradorDietaService.EditarRefeicao(
                request.Plano,
                request.RefeicaoId,
                request.AlimentoId,
                request.NovaQuantidade
            );

            return Ok(planoAtualizado);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao editar alimento");
            return StatusCode(500, new { message = ex.Message });
        }
    }
}