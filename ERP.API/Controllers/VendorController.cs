using System;
using System.Collections.Generic;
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
    public class VendorController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VendorController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryParameters parameters)
        {
            var repo = _unitOfWork.Repository<Vendor>();
            var pagedData = await repo.GetPaginatedListAsync(parameters);
            var itemsDto = _mapper.Map<List<VendorDto>>(pagedData.Items);
            var result = PaginatedResult<VendorDto>.Create(itemsDto, pagedData.TotalCount, pagedData.PageIndex, parameters.PageSize);
            return Ok(Result<PaginatedResult<VendorDto>>.Success(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var repo = _unitOfWork.Repository<Vendor>();
            var vendor = await repo.GetByIdAsync(id);
            if (vendor == null) return NotFound(Result<VendorDto>.Failure("Vendor not found."));
            var dto = _mapper.Map<VendorDto>(vendor);
            return Ok(Result<VendorDto>.Success(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendorDto dto)
        {
            var repo = _unitOfWork.Repository<Vendor>();
            var vendor = _mapper.Map<Vendor>(dto);

            vendor.GST ??= "";
            vendor.PAN ??= "";
            vendor.Email ??= "";
            vendor.Phone ??= "";
            vendor.Address ??= "";
            vendor.PaymentTerms ??= "COD";

            await repo.AddAsync(vendor);
            await _unitOfWork.SaveChangesAsync();

            // Create matching vendor ledger dynamically using Sundry Creditors group
            var creditorGroup = await _unitOfWork.Repository<AccountGroup>().GetQueryable()
                .FirstOrDefaultAsync(x => x.Name == "Sundry Creditors");
            int groupId = creditorGroup != null ? creditorGroup.Id : 2; // Fallback to Liabilities parent

            var ledgerRepo = _unitOfWork.Repository<Ledger>();
            var vendorLedger = new Ledger
            {
                Name = vendor.VendorName,
                AccountGroupId = groupId,
                OpeningBalance = vendor.OpeningBalance,
                OpeningBalanceType = "Cr",
                CurrentBalance = vendor.OpeningBalance,
                Description = $"Ledger Account for Vendor: {vendor.VendorName}"
            };
            await ledgerRepo.AddAsync(vendorLedger);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<VendorDto>(vendor);
            return Ok(Result<VendorDto>.Success(result, "Vendor created successfully."));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] VendorDto dto)
        {
            var repo = _unitOfWork.Repository<Vendor>();
            var vendor = await repo.GetByIdAsync(id);
            if (vendor == null) return NotFound(Result.Failure("Vendor not found."));

            _mapper.Map(dto, vendor);

            vendor.GST ??= "";
            vendor.PAN ??= "";
            vendor.Email ??= "";
            vendor.Phone ??= "";
            vendor.Address ??= "";
            vendor.PaymentTerms ??= "COD";

            repo.Update(vendor);
            await _unitOfWork.SaveChangesAsync();
            return Ok(Result.Success("Vendor updated successfully."));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var repo = _unitOfWork.Repository<Vendor>();
            var vendor = await repo.GetByIdAsync(id);
            if (vendor == null) return NotFound(Result.Failure("Vendor not found."));

            repo.Delete(vendor);
            await _unitOfWork.SaveChangesAsync();
            return Ok(Result.Success("Vendor deleted successfully."));
        }
    }
}
