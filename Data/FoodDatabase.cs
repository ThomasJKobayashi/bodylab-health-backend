using BodyLab.Models.DTOs;

namespace BodyLab.Data;

public static class FoodDatabase
{
    // Alimentos por categoria (100g)
    public static class Proteinas
    {
        public static List<AlimentoBase> Lista = new()
        {
            new AlimentoBase("Peito de Frango", 31, 0, 3.6, 165),
            new AlimentoBase("Filé de Tilápia", 26, 0, 3, 128),
            new AlimentoBase("Atum em Lata", 26, 0, 1, 116),
            new AlimentoBase("Ovo (unidade)", 6, 0.6, 5, 78, 50), // 1 ovo = 50g
            new AlimentoBase("Whey Protein (scoop)", 24, 3, 1, 120, 30),
            new AlimentoBase("Carne Moída Magra", 26, 0, 10, 209),
            new AlimentoBase("Peito de Peru", 29, 1, 1, 135),
        };
    }

    public static class Carboidratos
    {
        public static List<AlimentoBase> Lista = new()
        {
            new AlimentoBase("Arroz Branco Cozido", 2.7, 28, 0.3, 130),
            new AlimentoBase("Arroz Integral Cozido", 2.6, 23, 0.9, 112),
            new AlimentoBase("Batata Doce Cozida", 0.6, 20, 0.1, 86),
            new AlimentoBase("Macarrão Cozido", 5, 31, 0.9, 157),
            new AlimentoBase("Aveia", 13.2, 66, 6.9, 389),
            new AlimentoBase("Pão Integral (fatia)", 3.5, 12, 1, 69, 25),
            new AlimentoBase("Banana", 1.1, 23, 0.3, 89),
        };
    }

    public static class Gorduras
    {
        public static List<AlimentoBase> Lista = new()
        {
            new AlimentoBase("Azeite Extra Virgem (1 colher)", 0, 0, 14, 126, 13),
            new AlimentoBase("Castanha do Pará", 14, 12, 67, 656),
            new AlimentoBase("Amendoim", 26, 16, 49, 567),
            new AlimentoBase("Abacate", 2, 8.5, 15, 160),
            new AlimentoBase("Pasta de Amendoim (1 colher)", 4, 3.5, 8, 94, 16),
        };
    }

    public static class Vegetais
    {
        public static List<AlimentoBase> Lista = new()
        {
            new AlimentoBase("Brócolis", 2.8, 6.6, 0.4, 34),
            new AlimentoBase("Alface", 1.4, 2.9, 0.2, 15),
            new AlimentoBase("Tomate", 0.9, 3.9, 0.2, 18),
            new AlimentoBase("Cenoura", 0.9, 9.6, 0.2, 41),
        };
    }

    // Método para buscar alimento por nome
    public static AlimentoBase? BuscarPorNome(string nome)
    {
        var todosAlimentos = Proteinas.Lista
            .Concat(Carboidratos.Lista)
            .Concat(Gorduras.Lista)
            .Concat(Vegetais.Lista);

        return todosAlimentos.FirstOrDefault(a =>
            a.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
    }

    // Método para obter alimento com quantidade específica
    public static ItemAlimentarDto CriarItem(string nome, double quantidade)
    {
        var alimento = BuscarPorNome(nome);
        if (alimento == null)
            throw new Exception($"Alimento '{nome}' não encontrado");

        var fatorQuantidade = quantidade / alimento.PorcaoPadrao;

        return new ItemAlimentarDto
        {
            Nome = alimento.Nome,
            Quantidade = quantidade,
            ProteinaGramas = Math.Round(alimento.ProteinaPor100g * fatorQuantidade, 1),
            CarboidratoGramas = Math.Round(alimento.CarboidratoPor100g * fatorQuantidade, 1),
            GorduraGramas = Math.Round(alimento.GorduraPor100g * fatorQuantidade, 1),
            Calorias = Math.Round(alimento.CaloriasPor100g * fatorQuantidade, 1)
        };
    }
}

// Classe base para alimentos
public class AlimentoBase
{
    public string Nome { get; set; }
    public double ProteinaPor100g { get; set; }
    public double CarboidratoPor100g { get; set; }
    public double GorduraPor100g { get; set; }
    public double CaloriasPor100g { get; set; }
    public double PorcaoPadrao { get; set; } // Ex: ovo = 50g, scoop = 30g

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
}