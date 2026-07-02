using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Shared.DTOs;
using ERP.Shared.Models;
using Asp.Versioning;

namespace ERP.API.Controllers
{
    [ApiVersion("1.0")]
    [Authorize]
    public class CollectionController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CollectionController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryParameters parameters)
        {
            var repo = _unitOfWork.Repository<CollectionEntry>();
            IQueryable<CollectionEntry> query = repo.GetQueryable().Include(x => x.Customer);

            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(x => x.ReceiptNumber.Contains(parameters.SearchTerm) || x.Customer.CustomerName.Contains(parameters.SearchTerm));
            }

            int count = await query.CountAsync();
            var items = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var dataList = items.Select(x => new {
                x.Id,
                x.ReceiptNumber,
                x.CollectionDate,
                x.CustomerId,
                CustomerName = x.Customer != null ? x.Customer.CustomerName : "",
                x.Amount,
                x.PaymentMode,
                x.ChequeNumber,
                x.ChequeStatus,
                x.Remarks
            }).ToList();

            var result = PaginatedResult<object>.Create(dataList.Cast<object>().ToList(), count, parameters.PageNumber, parameters.PageSize);
            return Ok(Result<PaginatedResult<object>>.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CollectionEntry entry)
        {
            var repo = _unitOfWork.Repository<CollectionEntry>();
            var customerRepo = _unitOfWork.Repository<Customer>();

            var customer = await customerRepo.GetByIdAsync(entry.CustomerId);
            if (customer == null) return NotFound(Result.Failure("Customer not found."));

            entry.ReceiptNumber = "RCT-" + DateTime.UtcNow.Ticks.ToString().Substring(10);
            entry.CollectionDate = DateTime.UtcNow;
            entry.ChequeStatus = entry.PaymentMode == "Cheque" ? "Pending" : "Cleared";

            await repo.AddAsync(entry);

            customer.Outstanding -= entry.Amount;
            customerRepo.Update(customer);

            var ledgerRepo = _unitOfWork.Repository<Ledger>();
            var voucherRepo = _unitOfWork.Repository<Voucher>();

            var customerLedger = await ledgerRepo.GetQueryable().FirstOrDefaultAsync(x => x.Name == customer.CustomerName);
            if (customerLedger != null)
            {
                customerLedger.CurrentBalance -= entry.Amount;
                ledgerRepo.Update(customerLedger);
            }

            var targetLedgerName = (entry.PaymentMode == "Bank Transfer" || entry.PaymentMode == "Cheque") ? "HDFC Bank A/c" : "Cash Account";
            var cashOrBankLedger = await ledgerRepo.GetQueryable().FirstOrDefaultAsync(x => x.Name == targetLedgerName);
            if (cashOrBankLedger != null)
            {
                cashOrBankLedger.CurrentBalance += entry.Amount;
                ledgerRepo.Update(cashOrBankLedger);
            }

            var voucher = new Voucher
            {
                VoucherNumber = "JV-RCT-" + entry.ReceiptNumber.Substring(4),
                VoucherDate = DateTime.UtcNow,
                VoucherType = "Receipt",
                ReferenceNumber = entry.ReceiptNumber,
                Narration = $"Payment received from customer {customer.CustomerName}. Mode: {entry.PaymentMode}"
            };

            if (cashOrBankLedger != null)
            {
                voucher.Details.Add(new VoucherDetail
                {
                    LedgerId = cashOrBankLedger.Id,
                    DebitAmount = entry.Amount,
                    CreditAmount = 0
                });
            }

            if (customerLedger != null)
            {
                voucher.Details.Add(new VoucherDetail
                {
                    LedgerId = customerLedger.Id,
                    DebitAmount = 0,
                    CreditAmount = entry.Amount
                });
            }

            await voucherRepo.AddAsync(voucher);
            await _unitOfWork.SaveChangesAsync();

            return Ok(Result<CollectionEntry>.Success(entry, "Collection entry recorded and accounts updated."));
        }
    }
}
