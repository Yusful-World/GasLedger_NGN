namespace GasLedger_NGN.Domain.Entities
{
    public class Receipt
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SaleId { get; set; }
        public Sale Sale { get; set; } = default!;

        public long ReceiptNumber { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    }
}
