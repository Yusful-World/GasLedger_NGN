using GasLedger_NGN.Domain.Enums;

namespace GasLedger_NGN.Dtos
{
    public class CreateSaleRequest
    {
        public string? CustomerName { get; set; }

        public string? PhoneNumber { get; set; }

        public CustomerType CustomerType { get; set; } = CustomerType.EndUser;

        public decimal Quantity { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
    }
}
