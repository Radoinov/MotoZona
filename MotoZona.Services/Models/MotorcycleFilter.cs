namespace MotoZona.Services.Models
{
    // Филтър за търсене на мотори
    public class MotorcycleFilter
    {
        public bool? IsNew { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? Search { get; set; }
        public decimal? MaxPrice { get; set; }

        // "price_asc", "price_desc", "year", "newest"
        public string? Sort { get; set; }
    }
}
