using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Shared.DTOs;
using ERP.Shared.Models;
using Asp.Versioning;
using Microsoft.EntityFrameworkCore;

namespace ERP.API.Controllers
{
    [ApiVersion("1.0")]
    [Authorize]
    public class CustomerController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CustomerController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryParameters parameters)
        {
            var repo = _unitOfWork.Repository<Customer>();
            var pagedData = await repo.GetPaginatedListAsync(parameters);
            
            var itemsDto = _mapper.Map<List<CustomerDto>>(pagedData.Items);
            var result = PaginatedResult<CustomerDto>.Create(itemsDto, pagedData.TotalCount, pagedData.PageIndex, parameters.PageSize);
            
            return Ok(Result<PaginatedResult<CustomerDto>>.Success(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var repo = _unitOfWork.Repository<Customer>();
            var customer = await repo.GetByIdAsync(id);
            if (customer == null) return NotFound(Result<CustomerDto>.Failure("Customer not found."));

            var dto = _mapper.Map<CustomerDto>(customer);
            return Ok(Result<CustomerDto>.Success(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerDto dto)
        {
            var repo = _unitOfWork.Repository<Customer>();
            var customer = _mapper.Map<Customer>(dto);

            customer.CompanyName ??= "";
            customer.BillingAddress ??= "";
            customer.ShippingAddress ??= "";
            customer.GST ??= "";
            customer.PAN ??= "";
            customer.CustomerType ??= "Retail";
            customer.Email ??= "";
            customer.Phone ??= "";
            
            await repo.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            // Create ledger entry automatically using Sundry Debtors group
            var debtorGroup = await _unitOfWork.Repository<AccountGroup>().GetQueryable()
                .FirstOrDefaultAsync(x => x.Name == "Sundry Debtors");
            int groupId = debtorGroup != null ? debtorGroup.Id : 1; // Fallback to Assets parent

            var ledgerRepo = _unitOfWork.Repository<Ledger>();
            var customerLedger = new Ledger
            {
                Name = customer.CustomerName,
                AccountGroupId = groupId,
                OpeningBalance = customer.OpeningBalance,
                OpeningBalanceType = "Dr",
                CurrentBalance = customer.OpeningBalance,
                Description = $"Ledger Account for Customer: {customer.CustomerName}"
            };
            await ledgerRepo.AddAsync(customerLedger);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<CustomerDto>(customer);
            return Ok(Result<CustomerDto>.Success(result, "Customer created successfully."));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerDto dto)
        {
            var repo = _unitOfWork.Repository<Customer>();
            var customer = await repo.GetByIdAsync(id);
            if (customer == null) return NotFound(Result.Failure("Customer not found."));

            _mapper.Map(dto, customer);

            customer.CompanyName ??= "";
            customer.BillingAddress ??= "";
            customer.ShippingAddress ??= "";
            customer.GST ??= "";
            customer.PAN ??= "";
            customer.CustomerType ??= "Retail";
            customer.Email ??= "";
            customer.Phone ??= "";

            repo.Update(customer);
            await _unitOfWork.SaveChangesAsync();

            return Ok(Result.Success("Customer updated successfully."));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var repo = _unitOfWork.Repository<Customer>();
            var customer = await repo.GetByIdAsync(id);
            if (customer == null) return NotFound(Result.Failure("Customer not found."));

            repo.Delete(customer);
            await _unitOfWork.SaveChangesAsync();

            return Ok(Result.Success("Customer deleted successfully."));
        }
    }
}
