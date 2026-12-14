using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MotoZona.Data.Entities
{
    // Мотор (артикул), който се продава в магазина
    public class Motorcycle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете модел")]
        [StringLength(80)]
        [Display(Name = "Модел")]
        public string Model { get; set; } = "";

        [Display(Name = "Марка")]
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        [Display(Name = "Категория")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [Display(Name = "Нов мотор")]
        public bool IsNew { get; set; }

        [Range(1950, 2030, ErrorMessage = "Годината трябва да е между 1950 и 2030")]
        [Display(Name = "Година")]
        public int Year { get; set; }

        [Range(0, 500000, ErrorMessage = "Невалиден пробег")]
        [Display(Name = "Пробег (км)")]
        public int Mileage { get; set; }

        [Range(49, 3000, ErrorMessage = "Обемът трябва да е между 49 и 3000 куб.см")]
        [Display(Name = "Обем (куб.см)")]
        public int EngineCc { get; set; }

        [Range(1, 400, ErrorMessage = "Мощността трябва да е между 1 и 400 к.с.")]
        [Display(Name = "Мощност (к.с.)")]
        public int Power { get; set; }

        [StringLength(30)]
        [Display(Name = "Цвят")]
        public string? Color { get; set; }

        [Range(1, 1000000, ErrorMessage = "Въведете цена")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Цена (€)")]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        [Display(Name = "Наличност (бр.)")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Въведете описание")]
        [StringLength(4000)]
        [Display(Name = "Описание")]
        public string Description { get; set; } = "";

        [Display(Name = "Снимка")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Дата на добавяне")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        // Пълното име - например "Honda CBR650R"
        [NotMapped]
        public string FullName => (Brand != null ? Brand.Name + " " : "") + Model;
    }
}
