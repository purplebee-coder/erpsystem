using System.Threading.Tasks;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<Result<SalesInvoiceDto>> CreateInvoiceAsync(SalesInvoiceDto invoiceDto);
        Task<Result<PurchaseEntryDto>> CreatePurchaseEntryAsync(PurchaseEntryDto purchaseDto);
        Task<Result<DashboardDto>> GetDashboardMetricsAsync();
    }
}
