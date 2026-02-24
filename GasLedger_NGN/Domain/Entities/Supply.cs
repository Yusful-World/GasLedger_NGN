namespace GasLedger_NGN.Domain.Entities
{
    public class Supply : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public decimal QuantityReceived { get; set; }

        public decimal QuantityRemaining { get; set; }

        public decimal CostPerUnit { get; set; }

        public decimal DealerPrice { get; set; }

        public decimal EndUserPrice { get; set; }

        public DateTime SuppliedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
