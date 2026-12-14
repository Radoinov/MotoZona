using System.ComponentModel.DataAnnotations;

namespace MotoZona.Data.Entities
{
    // Заявка за сервиз или запитване от страницата "Контакти и сервиз"
    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Въведете име")]
        [StringLength(100)]
        [Display(Name = "Име")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Въведете телефон")]
        [StringLength(20)]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = "";

        [EmailAddress(ErrorMessage = "Невалиден имейл")]
        [StringLength(100)]
        [Display(Name = "Имейл")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Изберете вид услуга")]
        [StringLength(50)]
        [Display(Name = "Услуга")]
        public string ServiceType { get; set; } = "";

        [StringLength(100)]
        [Display(Name = "Мотор (марка и модел)")]
        public string? MotorcycleInfo { get; set; }

        [Display(Name = "Желана дата")]
        [DataType(DataType.Date)]
        public DateTime? PreferredDate { get; set; }

        [Required(ErrorMessage = "Напишете съобщение")]
        [StringLength(1000)]
        [Display(Name = "Съобщение")]
        public string Message { get; set; } = "";

        [Display(Name = "Изпратена на")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [Display(Name = "Обработена")]
        public bool IsProcessed { get; set; }
    }
}
