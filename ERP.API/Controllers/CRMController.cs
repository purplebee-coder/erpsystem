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
    public class CRMController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CRMController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet("leads")]
        public async Task<IActionResult> GetLeads([FromQuery] QueryParameters parameters)
        {
            var repo = _unitOfWork.Repository<Lead>();
            var pagedData = await repo.GetPaginatedListAsync(parameters);
            var itemsDto = _mapper.Map<List<LeadDto>>(pagedData.Items);
            var result = PaginatedResult<LeadDto>.Create(itemsDto, pagedData.TotalCount, pagedData.PageIndex, parameters.PageSize);
            return Ok(Result<PaginatedResult<LeadDto>>.Success(result));
        }

        [HttpPost("leads")]
        public async Task<IActionResult> CreateLead([FromBody] LeadDto dto)
        {
            var repo = _unitOfWork.Repository<Lead>();
            var lead = _mapper.Map<Lead>(dto);
            lead.Status = "New";
            await repo.AddAsync(lead);
            await _unitOfWork.SaveChangesAsync();
            var result = _mapper.Map<LeadDto>(lead);
            return Ok(Result<LeadDto>.Success(result, "Lead captured successfully."));
        }

        [HttpPut("leads/{id}/status")]
        public async Task<IActionResult> UpdateLeadStatus(int id, [FromBody] string status)
        {
            var repo = _unitOfWork.Repository<Lead>();
            var lead = await repo.GetByIdAsync(id);
            if (lead == null) return NotFound(Result.Failure("Lead not found."));

            lead.Status = status;
            repo.Update(lead);
            await _unitOfWork.SaveChangesAsync();
            return Ok(Result.Success("Lead status updated successfully."));
        }
    }
}
