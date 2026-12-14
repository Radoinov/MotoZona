using MotoZona.Data.Entities;

namespace MotoZona.Web.ViewModels
{
    public class CheckoutViewModel
    {
        public Order Order { get; set; } = new Order();
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal Total => Items.Sum(i => i.Motorcycle!.Price * i.Quantity);
    }
}
