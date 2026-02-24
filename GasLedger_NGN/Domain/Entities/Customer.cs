using GasLedger_NGN.Domain.Enums;

namespace GasLedger_NGN.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = default!;

        public string? PhoneNumber { get; set; }

        public CustomerType CustomerType { get; set; } = CustomerType.EndUser;

        public bool IsOneTime { get; set; } = false;

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
