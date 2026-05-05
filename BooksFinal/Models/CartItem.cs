using System.ComponentModel.DataAnnotations;

namespace BooksFinal.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int Quantity { get; set; }
    }
}