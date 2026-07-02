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
    public class ProductController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryParameters parameters)
        {
            var repo = _unitOfWork.Repository<Product>();
            
            IQueryable<Product> query = repo.GetQueryable()
                .Include(p => p.ProductSubCategory)
                    .ThenInclude(sc => sc.ProductCategory)
                .Include(p => p.Brand)
                .Include(p => p.Unit)
                .Include(p => p.Tax)
                .Include(p => p.Warehouse);

            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(parameters.SearchTerm) || 
                                         p.SKU.Contains(parameters.SearchTerm) || 
                                         p.Barcode.Contains(parameters.SearchTerm));
            }

            int count = await query.CountAsync();

            var items = await query
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var itemsDto = _mapper.Map<List<ProductDto>>(items);
            var result = PaginatedResult<ProductDto>.Create(itemsDto, count, parameters.PageNumber, parameters.PageSize);

            return Ok(Result<PaginatedResult<ProductDto>>.Success(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetQueryable()
                .Include(p => p.ProductSubCategory)
                    .ThenInclude(sc => sc.ProductCategory)
                .Include(p => p.Brand)
                .Include(p => p.Unit)
                .Include(p => p.Tax)
                .Include(p => p.Warehouse)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound(Result<ProductDto>.Failure("Product not found."));

            var dto = _mapper.Map<ProductDto>(product);
            return Ok(Result<ProductDto>.Success(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = _mapper.Map<Product>(dto);
            
            if (string.IsNullOrEmpty(product.ProductImagePath))
            {
                product.ProductImagePath = "/images/products/default.png";
            }

            product.Barcode ??= "";
            product.HSN ??= "";
            product.Brand = null!;
            product.ProductSubCategory = null!;
            product.Unit = null!;
            product.Tax = null!;
            product.Warehouse = null!;

            await repo.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<ProductDto>(product);
            return Ok(Result<ProductDto>.Success(result, "Product created successfully."));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetByIdAsync(id);
            if (product == null) return NotFound(Result.Failure("Product not found."));

            _mapper.Map(dto, product);

            product.Barcode ??= "";
            product.HSN ??= "";
            product.Brand = null!;
            product.ProductSubCategory = null!;
            product.Unit = null!;
            product.Tax = null!;
            product.Warehouse = null!;

            repo.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return Ok(Result.Success("Product updated successfully."));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var repo = _unitOfWork.Repository<Product>();
            var product = await repo.GetByIdAsync(id);
            if (product == null) return NotFound(Result.Failure("Product not found."));

            repo.Delete(product);
            await _unitOfWork.SaveChangesAsync();

            return Ok(Result.Success("Product deleted successfully."));
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _unitOfWork.Repository<ProductCategory>().GetAllAsync();
            var list = categories.Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Name }).ToList();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }

        [HttpGet("subcategories/{categoryId}")]
        public async Task<IActionResult> GetSubCategories(int categoryId)
        {
            var list = await _unitOfWork.Repository<ProductSubCategory>().GetQueryable()
                .Where(x => x.ProductCategoryId == categoryId)
                .Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Name })
                .ToListAsync();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }

        [HttpGet("brands")]
        public async Task<IActionResult> GetBrands()
        {
            var list = (await _unitOfWork.Repository<Brand>().GetAllAsync())
                .Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Name }).ToList();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }

        [HttpGet("units")]
        public async Task<IActionResult> GetUnits()
        {
            var list = (await _unitOfWork.Repository<Unit>().GetAllAsync())
                .Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Code }).ToList();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }

        [HttpGet("taxes")]
        public async Task<IActionResult> GetTaxes()
        {
            var list = (await _unitOfWork.Repository<TaxMaster>().GetAllAsync())
                .Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Name }).ToList();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }

        [HttpGet("warehouses")]
        public async Task<IActionResult> GetWarehouses()
        {
            var list = (await _unitOfWork.Repository<Warehouse>().GetAllAsync())
                .Select(x => new SimpleMasterDto { Id = x.Id, Name = x.Name }).ToList();
            return Ok(Result<List<SimpleMasterDto>>.Success(list));
        }
    }
}
