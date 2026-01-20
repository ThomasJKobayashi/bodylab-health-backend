using Bodylab.Models.DTOs;
using BodyLab.Models.DTOs;

namespace BodyLab.Services.Interfaces
{
    public interface ICalculadoraNutricionalService
    {
        ResultadoNutricional Calcular(EntradaNutricionalUsuario entrada);
    }
}
