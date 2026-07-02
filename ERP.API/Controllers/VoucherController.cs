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
    public class VoucherController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VoucherController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryParameters parameters)
        {
            var repo = _unitOfWork.Repository<Voucher>();
            IQueryable<Voucher> query = repo.GetQueryable()
                .Include(v => v.Details)
                    .ThenInclude(d => d.Ledger);

            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(v => v.VoucherNumber.Contains(parameters.SearchTerm) || v.Narration.Contains(parameters.SearchTerm));
            }

            int count = await query.CountAsync();
            var items = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var itemsDto = _mapper.Map<List<VoucherDto>>(items);
            var result = PaginatedResult<VoucherDto>.Create(itemsDto, count, parameters.PageNumber, parameters.PageSize);
            return Ok(Result<PaginatedResult<VoucherDto>>.Success(result));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VoucherDto dto)
        {
            var repo = _unitOfWork.Repository<Voucher>();
            var voucher = _mapper.Map<Voucher>(dto);
            voucher.VoucherDate = DateTime.UtcNow;

            decimal totalDebit = voucher.Details.Sum(x => x.DebitAmount);
            decimal totalCredit = voucher.Details.Sum(x => x.CreditAmount);

            if (totalDebit != totalCredit)
            {
                return BadRequest(Result.Failure("Debits must equal Credits for a valid Journal Voucher."));
            }

            await repo.AddAsync(voucher);

            var ledgerRepo = _unitOfWork.Repository<Ledger>();
            foreach (var detail in voucher.Details)
            {
                var ledger = await ledgerRepo.GetQueryable()
                    .Include(x => x.AccountGroup)
                    .FirstOrDefaultAsync(x => x.Id == detail.LedgerId);

                if (ledger != null)
                {
                    if (ledger.AccountGroup.Nature == "Asset" || ledger.AccountGroup.Nature == "Expense")
                    {
                        ledger.CurrentBalance += (detail.DebitAmount - detail.CreditAmount);
                    }
                    else
                    {
                        ledger.CurrentBalance += (detail.CreditAmount - detail.DebitAmount);
                    }
                    ledgerRepo.Update(ledger);
                }
            }

            await _unitOfWork.SaveChangesAsync();
            var result = _mapper.Map<VoucherDto>(voucher);
            return Ok(Result<VoucherDto>.Success(result, "Journal entry posted successfully."));
        }

        [HttpGet("trial-balance")]
        public async Task<IActionResult> GetTrialBalance()
        {
            var ledgerRepo = _unitOfWork.Repository<Ledger>();
            var voucherDetailRepo = _unitOfWork.Repository<VoucherDetail>();

            var ledgers = await ledgerRepo.GetQueryable()
                .Include(l => l.AccountGroup)
                .ToListAsync();

            var trialBalanceList = new List<TrialBalanceDto>();

            foreach (var ledger in ledgers)
            {
                var details = await voucherDetailRepo.GetQueryable()
                    .Where(x => x.LedgerId == ledger.Id)
                    .ToListAsync();

                decimal totalDebit = details.Sum(x => x.DebitAmount);
                decimal totalCredit = details.Sum(x => x.CreditAmount);

                decimal netBal = 0m;
                string balType = "Dr";

                if (ledger.AccountGroup.Nature == "Asset" || ledger.AccountGroup.Nature == "Expense")
                {
                    netBal = ledger.OpeningBalance + (totalDebit - totalCredit);
                    balType = netBal >= 0 ? "Dr" : "Cr";
                    netBal = Math.Abs(netBal);
                }
                else
                {
                    netBal = ledger.OpeningBalance + (totalCredit - totalDebit);
                    balType = netBal >= 0 ? "Cr" : "Dr";
                    netBal = Math.Abs(netBal);
                }

                trialBalanceList.Add(new TrialBalanceDto
                {
                    LedgerId = ledger.Id,
                    LedgerName = ledger.Name,
                    AccountGroupName = ledger.AccountGroup.Name,
                    Debit = totalDebit,
                    Credit = totalCredit,
                    Balance = netBal,
                    BalanceType = balType
                });
            }

            return Ok(Result<List<TrialBalanceDto>>.Success(trialBalanceList));
        }

        [HttpGet("ledgers")]
        public async Task<IActionResult> GetLedgers()
        {
            var list = await _unitOfWork.Repository<Ledger>().GetQueryable()
                .Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Name })
                .ToListAsync();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }
    }
}
