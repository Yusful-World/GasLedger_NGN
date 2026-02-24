using GasLedger_NGN.Domain.Entities;
using GasLedger_NGN.Dtos;

namespace GasLedger_NGN.Services.Interfaces
{
    public interface ISaleService
    {
        Task<Sale> CreateSaleAsync(CreateSaleRequest request);
    }
}
