using System.Reflection.Metadata;

namespace B2B_MarketPlace.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public Decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }
    }
}
