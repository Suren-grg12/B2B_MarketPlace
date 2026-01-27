using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace B2B_MarketPlace.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }

       [Column(TypeName = "decimal(18,2)")]
        public Decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }
    }
}
