namespace GasLedger_NGN.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = default!;

        public string Unit { get; set; } = default!; 

        public ICollection<Supply> Supplies { get; set; } = new List<Supply>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
