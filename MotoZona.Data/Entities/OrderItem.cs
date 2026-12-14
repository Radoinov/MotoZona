using System.ComponentModel.DataAnnotations.Schema;

namespace MotoZona.Data.Entities
{
    // Един мотор в поръчката
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int MotorcycleId { get; set; }
        public Motorcycle? Motorcycle { get; set; }

        // Пазим името и цената към момента на поръчката
        public string MotorcycleName { get; set; } = "";

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}
