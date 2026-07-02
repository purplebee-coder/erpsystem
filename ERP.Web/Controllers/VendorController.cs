using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class VendorController : Controller
    {
        private readonly ApiService _apiService;

        public VendorController(ApiService apiService)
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
            var url = $"vendor?PageNumber={page}&PageSize={length}&SearchTerm={search ?? ""}";
            
            var result = await _apiService.GetAsync<PaginatedResult<VendorDto>>(url);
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

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _apiService.GetAsync<VendorDto>($"vendor/{id}");
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendorDto dto)
        {
            var result = await _apiService.PostAsync<VendorDto, VendorDto>("vendor", dto);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromBody] VendorDto dto)
        {
            var result = await _apiService.PutAsync($"vendor/{id}", dto);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _apiService.DeleteAsync($"vendor/{id}");
            return Json(result);
        }
    }
}
