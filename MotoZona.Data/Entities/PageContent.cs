using System.ComponentModel.DataAnnotations;

namespace MotoZona.Data.Entities
{
    // Текстово съдържание на страница, което админът може да редактира
    // Key: "home", "contacts", "service"
    public class PageContent
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string Key { get; set; } = "";

        [Required(ErrorMessage = "Въведете заглавие")]
        [StringLength(100)]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Въведете текст")]
        [Display(Name = "Текст")]
        public string Content { get; set; } = "";

        [Display(Name = "Последна промяна")]
        public DateTime UpdatedOn { get; set; } = DateTime.Now;
    }
}
