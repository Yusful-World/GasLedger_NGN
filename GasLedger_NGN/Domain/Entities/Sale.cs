using GasLedger_NGN.Domain.Enums;

namespace GasLedger_NGN.Domain.Entities
{
    public class Sale : BaseEntity
    {
        public Guid SupplyId { get; set; }
        public Supply Supply { get; set; } = default!;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;

        public decimal QuantitySold { get; set; }

        public decimal PricePerUnit { get; set; }

        public decimal TotalAmount { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public DateTime SoldAt { get; set; } = DateTime.UtcNow;

        public Receipt? Receipt { get; set; }
    }
}
