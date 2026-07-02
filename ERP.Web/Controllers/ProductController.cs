using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApiService _apiService;

        public ProductController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Index()
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetList(int draw, int start, int length, string search)
        {
            if (length <= 0) length = 10;
            var page = (start / length) + 1;
            var url = $"product?PageNumber={page}&PageSize={length}&SearchTerm={search ?? ""}";
            
            var result = await _apiService.GetAsync<PaginatedResult<ProductDto>>(url);
            if (result.Succeeded)
            {
                return Json(new
                {
                    draw = draw,
                    recordsTotal = result.Data.TotalCount,
                    recordsFiltered = result.Data.TotalCount,
                    data = result.Data.Items
                });
            }

            return Json(new { draw = draw, recordsTotal = 0, recordsFiltered = 0, data = new string[] { } });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var result = await _apiService.PostAsync<ProductDto, ProductDto>("product", dto);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
        {
            var result = await _apiService.PutAsync($"product/{id}", dto);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _apiService.DeleteAsync($"product/{id}");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>("product/categories");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubCategories(int categoryId)
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>($"product/subcategories/{categoryId}");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetBrands()
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>("product/brands");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUnits()
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>("product/units");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTaxes()
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>("product/taxes");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetWarehouses()
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>("product/warehouses");
            return Json(result);
        }
    }
}
