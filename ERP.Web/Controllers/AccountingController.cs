using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;
using ERP.Shared.Models;

namespace ERP.Web.Controllers
{
    public class AccountingController : Controller
    {
        private readonly ApiService _apiService;

        public AccountingController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult TrialBalance()
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        public IActionResult Vouchers()
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetTrialBalance()
        {
            var result = await _apiService.GetAsync<List<TrialBalanceDto>>("voucher/trial-balance");
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetVouchersList(int draw, int start, int length, string search)
        {
            if (length <= 0) length = 10;
            var page = (start / length) + 1;
            var url = $"voucher?PageNumber={page}&PageSize={length}&SearchTerm={search ?? ""}";
            
            var result = await _apiService.GetAsync<PaginatedResult<VoucherDto>>(url);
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
        public async Task<IActionResult> GetLedgers()
        {
            var result = await _apiService.GetAsync<List<SimpleMasterDto>>("voucher/ledgers");
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVoucher([FromBody] VoucherDto dto)
        {
            var result = await _apiService.PostAsync<VoucherDto, VoucherDto>("voucher", dto);
            return Json(result);
        }
    }
}
