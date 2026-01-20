using Bodylab.Models.DTOs;
using BodyLab.Data;
using BodyLab.Models.DTOs;
using BodyLab.Models.Enums;
using BodyLab.Services.Interfaces;

namespace BodyLab.Services;

public class GeradorDietaService : IGeradorDietaService
{
    public PlanoAlimentar GerarDieta(EntradaNutricionalUsuario entrada, ResultadoNutricional calculo)
    {
        var refeicoes = new List<RefeicaoDto>();
        var nomesRefeicoes = ObterNomesRefeicoes(entrada.RefeicoesDia);

        // Calcular macros por refeição (distribuição igual por enquanto)
        var proteinaPorRefeicao = calculo.Macros.ProteinaGramas / entrada.RefeicoesDia;
        var carboPorRefeicao = calculo.Macros.CarboidratoGramas / entrada.RefeicoesDia;
        var gorduraPorRefeicao = calculo.Macros.GorduraGramas / entrada.RefeicoesDia;

        for (int i = 0; i < entrada.RefeicoesDia; i++)
        {
            var refeicao = CriarRefeicao(
                nomesRefeicoes[i],
                proteinaPorRefeicao,
                carboPorRefeicao,
                gorduraPorRefeicao
            );
            refeicoes.Add(refeicao);
        }

        return new PlanoAlimentar
        {
            Refeicoes = refeicoes,
            TotalDiario = CalcularTotalDiario(refeicoes),
            Estrategia = entrada.Estrategia,
            RefeicoesPorDia = entrada.RefeicoesDia
        };
    }

    public PlanoAlimentar EditarRefeicao(
        PlanoAlimentar plano,
        string refeicaoId,
        string alimentoId,
        double novaQuantidade)
    {
        // Encontrar refeição
        var refeicao = plano.Refeicoes.FirstOrDefault(r => r.Id == refeicaoId);
        if (refeicao == null)
            throw new Exception("Refeição não encontrada");

        // Encontrar alimento
        var alimento = refeicao.Alimentos.FirstOrDefault(a => a.Id == alimentoId);
        if (alimento == null)
            throw new Exception("Alimento não encontrado");

        // Calcular diferença de macros
        var diferencaProteina = alimento.ProteinaGramas;
        var diferencaCarbo = alimento.CarboidratoGramas;
        var diferencaGordura = alimento.GorduraGramas;

        // Atualizar alimento com nova quantidade
        var alimentoAtualizado = FoodDatabase.CriarItem(alimento.Nome, novaQuantidade);
        alimentoAtualizado.Id = alimento.Id;

        // Substituir na lista
        var index = refeicao.Alimentos.IndexOf(alimento);
        refeicao.Alimentos[index] = alimentoAtualizado;

        // Calcular nova diferença
        diferencaProteina = alimentoAtualizado.ProteinaGramas - diferencaProteina;
        diferencaCarbo = alimentoAtualizado.CarboidratoGramas - diferencaCarbo;
        diferencaGordura = alimentoAtualizado.GorduraGramas - diferencaGordura;

        // Recalcular totais da refeição
        RecalcularTotaisRefeicao(refeicao);

        // Ajustar outras refeições para compensar (distribuir diferença)
        AjustarOutrasRefeicoes(plano, refeicaoId, diferencaProteina, diferencaCarbo, diferencaGordura);

        // Recalcular total diário
        plano.TotalDiario = CalcularTotalDiario(plano.Refeicoes);

        return plano;
    }

    private RefeicaoDto CriarRefeicao(
        string nome,
        double proteina,
        double carbo,
        double gordura)
    {
        var alimentos = new List<ItemAlimentarDto>();

        // Adicionar proteína (exemplo: frango)
        var quantidadeProteina = (proteina / 31) * 100; // 31g proteína por 100g de frango
        alimentos.Add(FoodDatabase.CriarItem("Peito de Frango", quantidadeProteina));

        // Adicionar carboidrato (exemplo: arroz)
        var quantidadeCarbo = (carbo / 28) * 100; // 28g carbo por 100g de arroz
        alimentos.Add(FoodDatabase.CriarItem("Arroz Branco Cozido", quantidadeCarbo));

        // Adicionar gordura (exemplo: azeite)
        var quantidadeGordura = (gordura / 14) * 13; // 14g gordura por colher de azeite (13g)
        alimentos.Add(FoodDatabase.CriarItem("Azeite Extra Virgem (1 colher)", quantidadeGordura));

        // Adicionar vegetal
        alimentos.Add(FoodDatabase.CriarItem("Brócolis", 100));

        var refeicao = new RefeicaoDto
        {
            Nome = nome,
            Alimentos = alimentos
        };

        RecalcularTotaisRefeicao(refeicao);
        return refeicao;
    }

    private void RecalcularTotaisRefeicao(RefeicaoDto refeicao)
    {
        refeicao.ProteinaTotal = Math.Round(refeicao.Alimentos.Sum(a => a.ProteinaGramas), 1);
        refeicao.CarboidratoTotal = Math.Round(refeicao.Alimentos.Sum(a => a.CarboidratoGramas), 1);
        refeicao.GorduraTotal = Math.Round(refeicao.Alimentos.Sum(a => a.GorduraGramas), 1);
        refeicao.CaloriasTotais = Math.Round(refeicao.Alimentos.Sum(a => a.Calorias), 1);
    }

    private TotalDiarioDto CalcularTotalDiario(List<RefeicaoDto> refeicoes)
    {
        return new TotalDiarioDto
        {
            ProteinaGramas = Math.Round(refeicoes.Sum(r => r.ProteinaTotal), 1),
            CarboidratoGramas = Math.Round(refeicoes.Sum(r => r.CarboidratoTotal), 1),
            GorduraGramas = Math.Round(refeicoes.Sum(r => r.GorduraTotal), 1),
            Calorias = Math.Round(refeicoes.Sum(r => r.CaloriasTotais), 1)
        };
    }

    private void AjustarOutrasRefeicoes(
        PlanoAlimentar plano,
        string refeicaoEditadaId,
        double diferencaProteina,
        double diferencaCarbo,
        double diferencaGordura)
    {
        var outrasRefeicoes = plano.Refeicoes.Where(r => r.Id != refeicaoEditadaId).ToList();
        if (outrasRefeicoes.Count == 0) return;

        // Distribuir diferença igualmente entre outras refeições
        var ajusteProteinaPorRefeicao = -diferencaProteina / outrasRefeicoes.Count;
        var ajusteCarboPorRefeicao = -diferencaCarbo / outrasRefeicoes.Count;
        var ajusteGorduraPorRefeicao = -diferencaGordura / outrasRefeicoes.Count;

        foreach (var refeicao in outrasRefeicoes)
        {
            // Ajustar proporcionalmente o primeiro alimento de cada tipo
            var alimentoProteina = refeicao.Alimentos.FirstOrDefault();
            if (alimentoProteina != null && ajusteProteinaPorRefeicao != 0)
            {
                var novaQuantidade = alimentoProteina.Quantidade * (1 + ajusteProteinaPorRefeicao / alimentoProteina.ProteinaGramas);
                var alimentoAtualizado = FoodDatabase.CriarItem(alimentoProteina.Nome, Math.Max(10, novaQuantidade));
                alimentoAtualizado.Id = alimentoProteina.Id;
                refeicao.Alimentos[0] = alimentoAtualizado;
            }

            RecalcularTotaisRefeicao(refeicao);
        }
    }

    private List<string> ObterNomesRefeicoes(int quantidade)
    {
        var nomes = new List<string>
        {
            "Café da Manhã",
            "Almoço",
            "Lanche da Tarde",
            "Jantar",
            "Ceia"
        };
        return nomes.Take(quantidade).ToList();
    }
}