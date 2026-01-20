using System.ComponentModel.DataAnnotations;
using BodyLab.Models.Enums;


namespace Bodylab.Models.DTOs
{
    public class EntradaNutricionalUsuario
    {
        [Required]
        [Range(30, 500)]
        public double Peso { get; set; }
        [Range(60, 250)]
        [Required]
        public double AlturaCm { get; set; }
        [Required]
        public int Idade { get; set; }
        [Required]
        public Genero Genero { get; set; }
        [Required]
        public NivelAtividade NivelAtividade { get; set; }
        [Required]
        public Objetivo Objetivo { get; set; }
        [Required]
        public Estrategia Estrategia { get; set; }
        [Required]
        [Range(3, 5, ErrorMessage = "Número de refeições deve estar entre 3 e 5")]
        public int RefeicoesDia { get; set; }
        public List<string>? Preferencias { get; set; }
        public List<string>? Restricoes { get; set; }
    }
}
