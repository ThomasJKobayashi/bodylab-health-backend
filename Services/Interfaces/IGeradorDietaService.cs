using Bodylab.Models.DTOs;
using BodyLab.Models.DTOs;

namespace BodyLab.Services.Interfaces;

public interface IGeradorDietaService
{
    PlanoAlimentar GerarDieta(EntradaNutricionalUsuario entrada, ResultadoNutricional calculo);
    PlanoAlimentar EditarRefeicao(PlanoAlimentar plano, string refeicaoId, string alimentoId, double novaQuantidade);
}