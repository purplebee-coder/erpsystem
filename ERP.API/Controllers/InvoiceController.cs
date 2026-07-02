using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Shared.DTOs;
using ERP.Shared.Models;
using Asp.Versioning;

namespace ERP.API.Controllers
{
    [ApiVersion("1.0")]
    [Authorize]
    public class InvoiceController : BaseApiController
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InvoiceController(IInvoiceService invoiceService, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _invoiceService = invoiceService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpPost("sales")]
        public async Task<IActionResult> CreateSalesInvoice([FromBody] SalesInvoiceDto invoiceDto)
        {
            var result = await _invoiceService.CreateInvoiceAsync(invoiceDto);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("sales/{id}")]
        public async Task<IActionResult> GetSalesInvoiceById(int id)
        {
            var repo = _unitOfWork.Repository<SalesInvoice>();
            var invoice = await repo.GetQueryable()
                .Include(x => x.Customer)
                .Include(x => x.Details)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (invoice == null)
            {
                return NotFound(Result<SalesInvoiceDto>.Failure("Invoice not found."));
            }

            var dto = _mapper.Map<SalesInvoiceDto>(invoice);
            return Ok(Result<SalesInvoiceDto>.Success(dto));
        }

        [HttpPost("purchase")]
        public async Task<IActionResult> CreatePurchaseEntry([FromBody] PurchaseEntryDto purchaseDto)
        {
            var result = await _invoiceService.CreatePurchaseEntryAsync(purchaseDto);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _invoiceService.GetDashboardMetricsAsync();
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
