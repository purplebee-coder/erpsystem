using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly ApiService _apiService;

        public PurchaseController(ApiService apiService)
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

        [HttpPost]
        public async Task<IActionResult> CreatePurchase([FromBody] PurchaseEntryDto dto)
        {
            var result = await _apiService.PostAsync<PurchaseEntryDto, PurchaseEntryDto>("invoice/purchase", dto);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetVendors()
        {
            var result = await _apiService.GetAsync<PaginatedResult<VendorDto>>("vendor?PageNumber=1&PageSize=100");
            if (result.Succeeded)
            {
                var list = new List<SimpleMasterDto>();
                foreach (var v in result.Data.Items)
                {
                    list.Add(new SimpleMasterDto { Id = v.Id, Name = v.VendorName });
                }
                return Json(Result<List<SimpleMasterDto>>.Success(list));
            }
            return Json(Result<List<SimpleMasterDto>>.Failure("Failed to load vendors."));
        }
    }
}
