using GasLedger_NGN.Domain.Entities;
using GasLedger_NGN.Dtos;
using GasLedger_NGN.Services.Interfaces;

namespace GasLedger_NGN.Services
{
    public class SaleService : ISaleService
    {
        public Task<Sale> CreateSaleAsync(CreateSaleRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
