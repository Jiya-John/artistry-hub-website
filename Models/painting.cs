using static System.Collections.Specialized.BitVector32;

namespace final_project.Models
{
    public class painting
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public string PurchaseCode => $"ART-{Id:D4}";
    }
}

