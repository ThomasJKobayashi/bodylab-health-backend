namespace BodyLab.Models.DTOs
{
    public class ResultadoNutricional
    {
        public double Tmb { get; set; }
        public double GastoDiario { get; set; }
        public double AlvoCalorias { get; set; }
        public MacrosDto Macros { get; set; } = new();
        public double Imc { get; set; }
    }

    public class MacrosDto
    {
        public double ProteinaGramas { get; set; }
        public double GorduraGramas { get; set; }
        public double CarboidratoGramas { get; set; }
    }
}
