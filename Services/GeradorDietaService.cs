using Bodylab.Models.DTOs;
using BodyLab.Data;
using BodyLab.Models.DTOs;
using BodyLab.Services.Interfaces;

namespace BodyLab.Services;

public class GeradorDietaService : IGeradorDietaService
{
    public PlanoAlimentar GerarDieta(EntradaNutricionalUsuario entrada, ResultadoNutricional calculo)
    {
        var refeicoes = new List<RefeicaoDto>();
        var nomesRefeicoes = ObterNomesRefeicoes(entrada.RefeicoesDia);

        // Distribuir macros de forma inteligente por refeição
        var distribuicaoMacros = DistribuirMacrosPorRefeicao(
            nomesRefeicoes,
            calculo.Macros.ProteinaGramas,
            calculo.Macros.CarboidratoGramas,
            calculo.Macros.GorduraGramas
        );

        for (int i = 0; i < entrada.RefeicoesDia; i++)
        {
            var nomeRefeicao = nomesRefeicoes[i];
            var macrosRefeicao = distribuicaoMacros[i];

            var refeicao = CriarRefeicaoInteligente(
                nomeRefeicao,
                macrosRefeicao.proteina,
                macrosRefeicao.carboidrato,
                macrosRefeicao.gordura
            );

            refeicoes.Add(refeicao);
        }

        // AJUSTE FINAL: Garantir que calorias batem EXATAMENTE
        AjustarCaloriasFinais(refeicoes, calculo);

        return new PlanoAlimentar
        {
            Refeicoes = refeicoes,
            TotalDiario = CalcularTotalDiario(refeicoes),
            Estrategia = entrada.Estrategia,
            RefeicoesPorDia = entrada.RefeicoesDia
        };
    }

    // ========================================
    // DISTRIBUIÇÃO INTELIGENTE DE MACROS
    // ========================================

    private List<(double proteina, double carboidrato, double gordura)> DistribuirMacrosPorRefeicao(
        List<string> refeicoes,
        double proteinaTotal,
        double carboTotal,
        double gorduraTotal)
    {
        var distribuicao = new List<(double, double, double)>();

        // Proteína: distribuir igualmente
        var proteinaPorRefeicao = proteinaTotal / refeicoes.Count;

        // Gordura: distribuir igualmente
        var gorduraPorRefeicao = gorduraTotal / refeicoes.Count;

        // Carboidrato: distribuição inteligente
        var percentuaisCarbo = ObterPercentuaisCarboPorRefeicao(refeicoes);

        for (int i = 0; i < refeicoes.Count; i++)
        {
            var carboRefeicao = carboTotal * percentuaisCarbo[i];
            distribuicao.Add((proteinaPorRefeicao, carboRefeicao, gorduraPorRefeicao));
        }

        return distribuicao;
    }

    private List<double> ObterPercentuaisCarboPorRefeicao(List<string> refeicoes)
    {
        // Lógica: Mais carbo no café da manhã e pré-treino, menos na ceia
        return refeicoes.Select(nome => nome switch
        {
            "Café da Manhã" => 0.30,  // 30% do carbo total
            "Almoço" => 0.35,          // 35%
            "Lanche da Tarde" => 0.20, // 20%
            "Jantar" => 0.10,          // 10%
            "Ceia" => 0.05,            // 5%
            _ => 1.0 / refeicoes.Count // Distribuir igualmente se não reconhecer
        }).ToList();
    }

    // ========================================
    // CRIAÇÃO INTELIGENTE DE REFEIÇÃO
    // ========================================

    private RefeicaoDto CriarRefeicaoInteligente(
        string nomeRefeicao,
        double metaProteina,
        double metaCarbo,
        double metaGordura)
    {
        var alimentos = new List<ItemAlimentarDto>();
        Random random = new Random();

        // 1. PROTEÍNA
        var proteinas = FoodDatabase.ObterProteinasPorRefeicao(nomeRefeicao);
        var proteinaSelecionada = proteinas[random.Next(proteinas.Count)];

        var quantidadeProteina = proteinaSelecionada.CalcularQuantidadeParaMacro(metaProteina, "proteina");
        alimentos.Add(FoodDatabase.CriarItem(proteinaSelecionada.Nome, quantidadeProteina));

        // 2. CARBOIDRATO
        var carboidratos = FoodDatabase.ObterCarboidratosPorRefeicao(nomeRefeicao);
        var carboSelecionado = carboidratos[random.Next(carboidratos.Count)];

        var quantidadeCarbo = carboSelecionado.CalcularQuantidadeParaMacro(metaCarbo, "carboidrato");
        alimentos.Add(FoodDatabase.CriarItem(carboSelecionado.Nome, quantidadeCarbo));

        // 3. GORDURA
        var gorduras = FoodDatabase.Gorduras.Universal;
        var gorduraSelecionada = gorduras[random.Next(gorduras.Count)];

        // Ajustar meta de gordura considerando a gordura já presente nos outros alimentos
        var gorduraJaPresente = alimentos.Sum(a => a.GorduraGramas);
        var gorduraFaltante = Math.Max(0, metaGordura - gorduraJaPresente);

        if (gorduraFaltante > 2) // Só adiciona se faltar mais de 2g
        {
            var quantidadeGordura = gorduraSelecionada.CalcularQuantidadeParaMacro(gorduraFaltante, "gordura");
            alimentos.Add(FoodDatabase.CriarItem(gorduraSelecionada.Nome, quantidadeGordura));
        }

        // 4. VEGETAIS (exceto café da manhã e lanches)
        if (nomeRefeicao == "Almoço" || nomeRefeicao == "Jantar")
        {
            var vegetais = FoodDatabase.Vegetais.Universal;
            var vegetalSelecionado = vegetais[random.Next(vegetais.Count)];
            alimentos.Add(FoodDatabase.CriarItem(vegetalSelecionado.Nome, 100));
        }

        var refeicao = new RefeicaoDto
        {
            Nome = nomeRefeicao,
            Alimentos = alimentos
        };

        RecalcularTotaisRefeicao(refeicao);
        return refeicao;
    }

    // ========================================
    // EDIÇÃO DE REFEIÇÃO
    // ========================================

    public PlanoAlimentar EditarRefeicao(
        PlanoAlimentar plano,
        string refeicaoId,
        string alimentoId,
        double novaQuantidade)
    {
        var refeicao = plano.Refeicoes.FirstOrDefault(r => r.Id == refeicaoId);
        if (refeicao == null) throw new Exception("Refeição não encontrada");

        var alimento = refeicao.Alimentos.FirstOrDefault(a => a.Id == alimentoId);
        if (alimento == null) throw new Exception("Alimento não encontrado");

        // Salvar macros antigos
        var macrosAntigos = (alimento.ProteinaGramas, alimento.CarboidratoGramas, alimento.GorduraGramas);

        // Atualizar alimento
        var alimentoAtualizado = FoodDatabase.CriarItem(alimento.Nome, novaQuantidade);
        alimentoAtualizado.Id = alimento.Id;

        var index = refeicao.Alimentos.IndexOf(alimento);
        refeicao.Alimentos[index] = alimentoAtualizado;

        // Calcular diferença
        var diferencaProteina = alimentoAtualizado.ProteinaGramas - macrosAntigos.ProteinaGramas;
        var diferencaCarbo = alimentoAtualizado.CarboidratoGramas - macrosAntigos.CarboidratoGramas;
        var diferencaGordura = alimentoAtualizado.GorduraGramas - macrosAntigos.GorduraGramas;

        // Recalcular totais
        RecalcularTotaisRefeicao(refeicao);

        // Compensar diferença em outras refeições
        AjustarOutrasRefeicoes(plano, refeicaoId, diferencaProteina, diferencaCarbo, diferencaGordura);

        plano.TotalDiario = CalcularTotalDiario(plano.Refeicoes);
        return plano;
    }

    // ========================================
    // MÉTODOS AUXILIARES
    // ========================================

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

        var ajusteProteinaPorRefeicao = -diferencaProteina / outrasRefeicoes.Count;
        var ajusteCarboPorRefeicao = -diferencaCarbo / outrasRefeicoes.Count;
        var ajusteGorduraPorRefeicao = -diferencaGordura / outrasRefeicoes.Count;

        foreach (var refeicao in outrasRefeicoes)
        {
            // Ajustar primeiro alimento de proteína
            var alimentoProteina = refeicao.Alimentos.FirstOrDefault();
            if (alimentoProteina != null && Math.Abs(ajusteProteinaPorRefeicao) > 1)
            {
                var novaQuantidade = alimentoProteina.Quantidade * (1 + ajusteProteinaPorRefeicao / Math.Max(1, alimentoProteina.ProteinaGramas));
                var atualizado = FoodDatabase.CriarItem(alimentoProteina.Nome, Math.Max(10, novaQuantidade));
                atualizado.Id = alimentoProteina.Id;
                refeicao.Alimentos[0] = atualizado;
            }

            RecalcularTotaisRefeicao(refeicao);
        }
    }

    private List<string> ObterNomesRefeicoes(int quantidade)
    {
        var nomes = new List<string> { "Café da Manhã", "Almoço", "Lanche da Tarde", "Jantar", "Ceia" };
        return nomes.Take(quantidade).ToList();
    }

    // ========================================
    // AJUSTE FINAL DE CALORIAS
    // ========================================

    private void AjustarCaloriasFinais(List<RefeicaoDto> refeicoes, ResultadoNutricional calculo)
    {
        var totalAtual = CalcularTotalDiario(refeicoes);

        // Calcular diferenças
        var diferencaProteina = calculo.Macros.ProteinaGramas - totalAtual.ProteinaGramas;
        var diferencaCarbo = calculo.Macros.CarboidratoGramas - totalAtual.CarboidratoGramas;
        var diferencaGordura = calculo.Macros.GorduraGramas - totalAtual.GorduraGramas;

        // Tolerância de 5g por macro (equivalente a ~20-45 kcal)
        var tolerancia = 5.0;

        // Ajustar CARBOIDRATO (mais fácil de ajustar)
        if (Math.Abs(diferencaCarbo) > tolerancia)
        {
            AjustarMacroNaRefeicao(refeicoes, "carboidrato", diferencaCarbo);
        }

        // Ajustar PROTEÍNA
        if (Math.Abs(diferencaProteina) > tolerancia)
        {
            AjustarMacroNaRefeicao(refeicoes, "proteina", diferencaProteina);
        }

        // Ajustar GORDURA
        if (Math.Abs(diferencaGordura) > tolerancia)
        {
            AjustarMacroNaRefeicao(refeicoes, "gordura", diferencaGordura);
        }

        // Recalcular totais após ajustes
        foreach (var refeicao in refeicoes)
        {
            RecalcularTotaisRefeicao(refeicao);
        }
    }

    private void AjustarMacroNaRefeicao(List<RefeicaoDto> refeicoes, string tipoMacro, double diferenca)
    {
        // Priorizar ajustar na maior refeição (geralmente almoço)
        var refeicaoAlvo = refeicoes.OrderByDescending(r => r.CaloriasTotais).First();

        // Encontrar alimento do tipo correto
        var alimentoParaAjustar = tipoMacro switch
        {
            "proteina" => refeicaoAlvo.Alimentos.OrderByDescending(a => a.ProteinaGramas).FirstOrDefault(),
            "carboidrato" => refeicaoAlvo.Alimentos.OrderByDescending(a => a.CarboidratoGramas).FirstOrDefault(),
            "gordura" => refeicaoAlvo.Alimentos.OrderByDescending(a => a.GorduraGramas).FirstOrDefault(),
            _ => null
        };

        if (alimentoParaAjustar == null) return;

        // Calcular nova quantidade
        var macroAtual = tipoMacro switch
        {
            "proteina" => alimentoParaAjustar.ProteinaGramas,
            "carboidrato" => alimentoParaAjustar.CarboidratoGramas,
            "gordura" => alimentoParaAjustar.GorduraGramas,
            _ => 0
        };

        if (macroAtual == 0) return;

        var fatorAjuste = (macroAtual + diferenca) / macroAtual;
        var novaQuantidade = alimentoParaAjustar.Quantidade * fatorAjuste;

        // Garantir quantidade mínima
        novaQuantidade = Math.Max(10, novaQuantidade);

        // Atualizar alimento
        var alimentoAtualizado = FoodDatabase.CriarItem(alimentoParaAjustar.Nome, novaQuantidade);
        alimentoAtualizado.Id = alimentoParaAjustar.Id;

        var index = refeicaoAlvo.Alimentos.IndexOf(alimentoParaAjustar);
        refeicaoAlvo.Alimentos[index] = alimentoAtualizado;
    }
}