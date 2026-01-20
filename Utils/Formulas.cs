using System.Reflection;
using BodyLab.Models.Enums;

namespace BodyLab.Utils;

/// <summary>
/// Fórmulas científicas para cálculos nutricionais
/// Baseado em Mifflin-St Jeor (padrão ouro)
/// </summary>
public static class Formulas
{
    /// <summary>
    /// FÓRMULA MIFFLIN-ST JEOR
    /// Homens: TMB = (10 × peso) + (6.25 × altura) − (5 × idade) + 5
    /// Mulheres: TMB = (10 × peso) + (6.25 × altura) − (5 × idade) − 161
    /// </summary>
    public static double CalcularTMB(double Peso, double AlturaCm, int Idade, Genero Genero)
    {
        double TmbBase = (10 * Peso) + (6.25 * AlturaCm) - (5 * Idade);
        return Genero == Genero.Masculino ? TmbBase + 5 : TmbBase - 161;
    }

    /// <summary>
    /// TDEE = TMB × fator de atividade
    /// </summary>
    public static double CalcularGastoEnergetico(double tmb, NivelAtividade nivelAtividade)
    {
        double multiplicador = nivelAtividade switch
        {
            NivelAtividade.Sedentario => 1.2,
            NivelAtividade.Leve => 1.375,
            NivelAtividade.Moderado => 1.55,
            NivelAtividade.Alto => 1.725,
            NivelAtividade.Atleta => 1.9,
            _ => 1.2
        };

        return tmb * multiplicador;
    }

    /// <summary>
    /// Ajuste calórico por objetivo
    /// </summary>
    public static double CalcularAlvoCalorias(double gastoEnergetico, Objetivo objetivo)
    {
        double ajuste = objetivo switch
        {
            Objetivo.PerderGordura => 0.8,      // -20%
            Objetivo.GanharMassa => 1.1,   // +10%
            Objetivo.ManterPeso => 0.9,       // -10%
            _ => 1.0
        };

        return Math.Round(gastoEnergetico * ajuste);
    }

    /// <summary>
    /// Calcular macronutrientes
    /// </summary>
    public static (double proteina, double carboidrato, double gordura) CalcularMacros(
        double alvoCalorias,
        double peso,
        Objetivo objetivo)
    {
        // 1. Proteína (âncora da dieta)
        double proteinaPorKg = objetivo switch
        {
            Objetivo.PerderGordura => 2.2,
            Objetivo.GanharMassa => 2.0,
            Objetivo.ManterPeso => 2.2,
            _ => 2.0
        };
        double proteina = Math.Round(peso * proteinaPorKg);

        // 2. Gordura (0.8-1g/kg)
        double gordura = Math.Round(peso * 0.9);

        // 3. Carboidrato (calorias restantes)
        double proteinaCalorias = proteina * 4;
        double gorduraCalorias = gordura * 9;
        double restoCalorias = alvoCalorias - proteinaCalorias - gorduraCalorias;
        double carboidratos = Math.Round(restoCalorias / 4);

        return (proteina, carboidratos, gordura);
    }

    /// <summary>
    /// IMC (apenas informativo)
    /// </summary>
    public static double CalcularImc(double peso, double altura)
    {
        return Math.Round(peso / Math.Pow(altura / 100, 2), 1);
    }
}