using Bodylab.Models.DTOs;

namespace BodyLab.Models.DTOs;

public class GerarDietaRequest
{
    public EntradaNutricionalUsuario EntradaUsuario { get; set; } = new();
    public ResultadoNutricional Calculo { get; set; } = new();
}

public class EditarAlimentoRequest
{
    public PlanoAlimentar Plano { get; set; } = new();
    public string RefeicaoId { get; set; } = string.Empty;
    public string AlimentoId { get; set; } = string.Empty;
    public double NovaQuantidade { get; set; }
}