using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class CRMController : Controller
    {
        private readonly ApiService _apiService;

        public CRMController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Leads()
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetLeads(int draw, int start, int length, string search)
        {
            if (length <= 0) length = 10;
            var page = (start / length) + 1;
            var url = $"crm/leads?PageNumber={page}&PageSize={length}&SearchTerm={search ?? ""}";
            
            var result = await _apiService.GetAsync<PaginatedResult<LeadDto>>(url);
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
        public async Task<IActionResult> CreateLead([FromBody] LeadDto lead)
        {
            var result = await _apiService.PostAsync<LeadDto, LeadDto>("crm/leads", lead);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var result = await _apiService.PutAsync($"crm/leads/{id}/status", status);
            return Json(result);
        }
    }
}
