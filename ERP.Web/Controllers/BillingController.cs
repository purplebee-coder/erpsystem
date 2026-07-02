using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class BillingController : Controller
    {
        private readonly ApiService _apiService;

        public BillingController(ApiService apiService)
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
        public async Task<IActionResult> CreateInvoice([FromBody] SalesInvoiceDto dto)
        {
            var result = await _apiService.PostAsync<SalesInvoiceDto, SalesInvoiceDto>("invoice/sales", dto);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Print(int id)
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }
            var result = await _apiService.GetAsync<SalesInvoiceDto>($"invoice/sales/{id}");
            if (result.Succeeded)
            {
                return View(result.Data);
            }
            return RedirectToAction("Index");
        }
    }
}
