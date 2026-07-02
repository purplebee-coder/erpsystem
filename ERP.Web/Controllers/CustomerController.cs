using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApiService _apiService;

        public CustomerController(ApiService apiService)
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
            var url = $"customer?PageNumber={page}&PageSize={length}&SearchTerm={search ?? ""}";
            
            var result = await _apiService.GetAsync<PaginatedResult<CustomerDto>>(url);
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
        public async Task<IActionResult> Create([FromBody] CustomerDto dto)
        {
            var result = await _apiService.PostAsync<CustomerDto, CustomerDto>("customer", dto);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerDto dto)
        {
            var result = await _apiService.PutAsync($"customer/{id}", dto);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _apiService.DeleteAsync($"customer/{id}");
            return Json(result);
        }
    }
}
