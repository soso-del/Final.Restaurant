using System.ComponentModel.DataAnnotations.Schema;

namespace Final.Restaurant.Models
{
    public class Basket
    {
        public int Id { get; set; }

        [Column("productId")]
        public int ProductId { get; set; }

        public int quantity { get; set; }

        public int price { get; set; }    
    }
}
