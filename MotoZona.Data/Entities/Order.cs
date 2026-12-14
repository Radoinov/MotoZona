using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MotoZona.Data.Entities
{
    // Поръчка, направена от клиент
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        [Display(Name = "Дата")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Въведете име")]
        [StringLength(100)]
        [Display(Name = "Име и фамилия")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Въведете телефон")]
        [StringLength(20)]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Въведете адрес за доставка")]
        [StringLength(200)]
        [Display(Name = "Адрес за доставка")]
        public string Address { get; set; } = "";

        [StringLength(500)]
        [Display(Name = "Бележка")]
        public string? Note { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        [Display(Name = "Обща сума")]
        public decimal Total { get; set; }

        [Display(Name = "Статус")]
        public OrderStatus Status { get; set; } = OrderStatus.New;

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public enum OrderStatus
    {
        [Display(Name = "Нова")]
        New = 0,
        [Display(Name = "Потвърдена")]
        Confirmed = 1,
        [Display(Name = "Изпратена")]
        Shipped = 2,
        [Display(Name = "Завършена")]
        Completed = 3,
        [Display(Name = "Отказана")]
        Cancelled = 4
    }
}
