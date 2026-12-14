using System.ComponentModel.DataAnnotations;

namespace MotoZona.Data.Entities
{
    // Марка мотори (Honda, Yamaha, BMW и т.н.)
    public class Brand
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете име на марката")]
        [StringLength(50)]
        [Display(Name = "Марка")]
        public string Name { get; set; } = "";

        [StringLength(50)]
        [Display(Name = "Държава")]
        public string? Country { get; set; }

        [StringLength(1000)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "Лого (снимка)")]
        public string? LogoUrl { get; set; }

        public List<Motorcycle> Motorcycles { get; set; } = new List<Motorcycle>();
    }
}
