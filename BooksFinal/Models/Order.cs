using System.ComponentModel.DataAnnotations;

namespace BooksFinal.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }
    }
}