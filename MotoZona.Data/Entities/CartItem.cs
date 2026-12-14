namespace MotoZona.Data.Entities
{
    // Ред в количката на клиента
    public class CartItem
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        public int MotorcycleId { get; set; }
        public Motorcycle? Motorcycle { get; set; }

        public int Quantity { get; set; }
    }
}
