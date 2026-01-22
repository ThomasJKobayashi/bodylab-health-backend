using BodyLab.Models.DTOs;

namespace BodyLab.Data;

public static class FoodDatabase
{
    // ========================================
    // ALIMENTOS POR CATEGORIA (100g base)
    // ========================================

    public static class Proteinas
    {
        public static List<AlimentoBase> CafeDaManha = new()
        {
            new AlimentoBase("Ovo (unidade)", 6, 0.6, 5, 78, 50),
            new AlimentoBase("Whey Protein (scoop)", 24, 3, 1, 120, 30),
            new AlimentoBase("Queijo Cottage", 11, 3.4, 4.3, 98),
            new AlimentoBase("Iogurte Grego Natural", 10, 3.6, 0.4, 59),
            new AlimentoBase("Peito de Peru Fatiado", 29, 1, 1, 135),
        };

        public static List<AlimentoBase> AlmocoJantar = new()
        {
            new AlimentoBase("Peito de Frango Grelhado", 31, 0, 3.6, 165),
            new AlimentoBase("Filé de Tilápia", 26, 0, 3, 128),
            new AlimentoBase("Carne Moída Magra (Patinho)", 26, 0, 10, 209),
            new AlimentoBase("Atum em Lata (água)", 26, 0, 1, 116),
            new AlimentoBase("Salmão", 20, 0, 13, 208),
        };

        public static List<AlimentoBase> Lanches = new()
        {
            new AlimentoBase("Whey Protein (scoop)", 24, 3, 1, 120, 30),
            new AlimentoBase("Atum em Lata (água)", 26, 0, 1, 116),
            new AlimentoBase("Peito de Peru Fatiado", 29, 1, 1, 135),
            new AlimentoBase("Queijo Cottage", 11, 3.4, 4.3, 98),
        };
    }

    public static class Carboidratos
    {
        public static List<AlimentoBase> CafeDaManha = new()
        {
            new AlimentoBase("Aveia em Flocos", 13.2, 66, 6.9, 389),
            new AlimentoBase("Pão Integral (fatia)", 3.5, 12, 1, 69, 25),
            new AlimentoBase("Tapioca (unidade)", 0.2, 26, 0.1, 98, 50),
            new AlimentoBase("Banana", 1.1, 23, 0.3, 89),
            new AlimentoBase("Mamão Papaya", 0.5, 11, 0.1, 43),
        };

        public static List<AlimentoBase> AlmocoJantar = new()
        {
            new AlimentoBase("Arroz Branco Cozido", 2.7, 28, 0.3, 130),
            new AlimentoBase("Arroz Integral Cozido", 2.6, 23, 0.9, 112),
            new AlimentoBase("Batata Doce Cozida", 0.6, 20, 0.1, 86),
            new AlimentoBase("Macarrão Integral Cozido", 5, 26, 1.5, 124),
            new AlimentoBase("Batata Inglesa Cozida", 2, 17, 0.1, 77),
        };

        public static List<AlimentoBase> Lanches = new()
        {
            new AlimentoBase("Banana", 1.1, 23, 0.3, 89),
            new AlimentoBase("Maçã", 0.3, 14, 0.2, 52),
            new AlimentoBase("Pão Integral (fatia)", 3.5, 12, 1, 69, 25),
            new AlimentoBase("Batata Doce Cozida", 0.6, 20, 0.1, 86),
        };
    }

    public static class Gorduras
    {
        public static List<AlimentoBase> Universal = new()
        {
            new AlimentoBase("Azeite Extra Virgem (1 colher)", 0, 0, 14, 126, 13),
            new AlimentoBase("Castanha do Pará (unidade)", 2.8, 2.4, 13.4, 131, 5),
            new AlimentoBase("Amendoim Torrado (porção)", 13, 8, 24.5, 283, 50),
            new AlimentoBase("Abacate (1/4)", 0.5, 2.1, 3.75, 40, 25),
            new AlimentoBase("Pasta de Amendoim (1 colher)", 4, 3.5, 8, 94, 16),
        };
    }

    public static class Vegetais
    {
        public static List<AlimentoBase> Universal = new()
        {
            new AlimentoBase("Brócolis Cozido", 2.8, 6.6, 0.4, 34),
            new AlimentoBase("Alface Americana", 1.4, 2.9, 0.2, 15),
            new AlimentoBase("Tomate", 0.9, 3.9, 0.2, 18),
            new AlimentoBase("Cenoura Crua", 0.9, 9.6, 0.2, 41),
            new AlimentoBase("Couve Refogada", 3.3, 8.8, 0.9, 49),
            new AlimentoBase("Abobrinha Grelhada", 1.2, 3.1, 0.3, 17),
        };
    }

    // ========================================
    // MÉTODOS DE BUSCA
    // ========================================

    public static AlimentoBase? BuscarPorNome(string nome)
    {
        var todosAlimentos = Proteinas.CafeDaManha
            .Concat(Proteinas.AlmocoJantar)
            .Concat(Proteinas.Lanches)
            .Concat(Carboidratos.CafeDaManha)
            .Concat(Carboidratos.AlmocoJantar)
            .Concat(Carboidratos.Lanches)
            .Concat(Gorduras.Universal)
            .Concat(Vegetais.Universal);

        return todosAlimentos.FirstOrDefault(a =>
            a.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
    }

    public static ItemAlimentarDto CriarItem(string nome, double quantidade)
    {
        var alimento = BuscarPorNome(nome);
        if (alimento == null)
            throw new Exception($"Alimento '{nome}' não encontrado");

        var fatorQuantidade = quantidade / alimento.PorcaoPadrao;

        return new ItemAlimentarDto
        {
            Nome = alimento.Nome,
            Quantidade = Math.Round(quantidade, 1),
            ProteinaGramas = Math.Round(alimento.ProteinaPor100g * fatorQuantidade, 1),
            CarboidratoGramas = Math.Round(alimento.CarboidratoPor100g * fatorQuantidade, 1),
            GorduraGramas = Math.Round(alimento.GorduraPor100g * fatorQuantidade, 1),
            Calorias = Math.Round(alimento.CaloriasPor100g * fatorQuantidade, 1)
        };
    }

    // ========================================
    // SELEÇÃO INTELIGENTE DE ALIMENTOS
    // ========================================

    public static List<AlimentoBase> ObterProteinasPorRefeicao(string tipoRefeicao)
    {
        return tipoRefeicao switch
        {
            "Café da Manhã" => Proteinas.CafeDaManha,
            "Lanche da Tarde" or "Ceia" => Proteinas.Lanches,
            _ => Proteinas.AlmocoJantar
        };
    }

    public static List<AlimentoBase> ObterCarboidratosPorRefeicao(string tipoRefeicao)
    {
        return tipoRefeicao switch
        {
            "Café da Manhã" => Carboidratos.CafeDaManha,
            "Lanche da Tarde" or "Ceia" => Carboidratos.Lanches,
            _ => Carboidratos.AlmocoJantar
        };
    }
}

// ========================================
// CLASSE BASE DE ALIMENTOS
// ========================================

public class AlimentoBase
{
    public string Nome { get; set; }
    public double ProteinaPor100g { get; set; }
    public double CarboidratoPor100g { get; set; }
    public double GorduraPor100g { get; set; }
    public double CaloriasPor100g { get; set; }
    public double PorcaoPadrao { get; set; }

    public AlimentoBase(
        string nome,
        double proteina,
        double carbo,
        double gordura,
        double calorias,
        double porcaoPadrao = 100)
    {
        Nome = nome;
        ProteinaPor100g = proteina;
        CarboidratoPor100g = carbo;
        GorduraPor100g = gordura;
        CaloriasPor100g = calorias;
        PorcaoPadrao = porcaoPadrao;
    }

    // Calcula quantidade necessária para atingir X gramas de macro
    public double CalcularQuantidadeParaMacro(double gramasDesejadas, string macro)
    {
        double gramasPor100 = macro switch
        {
            "proteina" => ProteinaPor100g,
            "carboidrato" => CarboidratoPor100g,
            "gordura" => GorduraPor100g,
            _ => 0
        };

        if (gramasPor100 == 0) return 0;

        return (gramasDesejadas / gramasPor100) * PorcaoPadrao;
    }
}