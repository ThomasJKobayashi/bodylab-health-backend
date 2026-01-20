using BodyLab.Models.Enums;

namespace BodyLab.Models.DTOs
{
    public class PlanoAlimentar
    {
        public List<RefeicaoDto> Refeicoes { get; set; } = new();
        public TotalDiarioDto TotalDiario { get; set; } = new();
        public Estrategia Estrategia { get; set; }
        public int RefeicoesPorDia { get; set; }
    }

    public class RefeicaoDto
    {

        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nome { get; set; } = string.Empty;
        public List<ItemAlimentarDto> Alimentos { get; set; } = new();
        public double ProteinaTotal { get; set; }
        public double CarboidratoTotal { get; set; }
        public double GorduraTotal { get; set; }
        public double CaloriasTotais { get; set; }
    }

    public class ItemAlimentarDto 
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nome { get; set; } = string.Empty;
        public double Quantidade { get; set; }  // gramas
        public double ProteinaGramas { get; set; }   // gramas
        public double CarboidratoGramas { get; set; }     // gramas
        public double GorduraGramas { get; set; }       // gramas
        public double Calorias { get; set; }  // kcal
    }

    public class TotalDiarioDto 
    {
        public double ProteinaGramas { get; set; }
        public double CarboidratoGramas { get; set; }
        public double GorduraGramas { get; set; }
        public double Calorias { get; set; }
    }
}
