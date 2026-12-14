using System.ComponentModel.DataAnnotations;

namespace MotoZona.Data.Entities
{
    // Категория мотори (Спортни, Нейкид, Туристически и т.н.)
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете име на категорията")]
        [StringLength(50)]
        [Display(Name = "Име")]
        public string Name { get; set; } = "";

        [StringLength(500)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        public List<Motorcycle> Motorcycles { get; set; } = new List<Motorcycle>();
    }
}
