using Bodylab.Models.DTOs;
using BodyLab.Models.DTOs;
using BodyLab.Services.Interfaces;
using BodyLab.Utils;

namespace BodyLab.Services;

public class CalculadoraNutricionalService : ICalculadoraNutricionalService
{
    public ResultadoNutricional Calcular(EntradaNutricionalUsuario entradaUsuario)
    {
        // 1. Calcular TMB (Mifflin-St Jeor)
        double tmb = Formulas.CalcularTMB(
            entradaUsuario.Peso,
            entradaUsuario.AlturaCm,
            entradaUsuario.Idade,
            entradaUsuario.Genero
        );

        // 2. Calcular gastoDiario
        double gastoDiario = Formulas.CalcularGastoEnergetico(tmb, entradaUsuario.NivelAtividade);

        // 3. Ajustar calorias por objetivo
        double alvoCalorias = Formulas.CalcularAlvoCalorias(gastoDiario, entradaUsuario.Objetivo);

        // 4. Calcular macros
        var (proteina, carboidrato, gordura) = Formulas.CalcularMacros(
            alvoCalorias,
            entradaUsuario.Peso,
            entradaUsuario.Objetivo
        );

        // 5. Calcular IMC (informativo)
        double imc = Formulas.CalcularImc(entradaUsuario.Peso, entradaUsuario.AlturaCm);

        return new ResultadoNutricional
        {
            Tmb = Math.Round(tmb),
            GastoDiario = Math.Round(gastoDiario),
            AlvoCalorias = alvoCalorias,
            Macros = new MacrosDto
            {
                ProteinaGramas = proteina,
                CarboidratoGramas = carboidrato,
                GorduraGramas = gordura
            },
            Imc = imc
        };
    }
}