using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;

namespace ERP.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            if (!Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Login", "Account");
            }

            var dashboardResult = await _apiService.GetAsync<DashboardDto>("invoice/dashboard");
            if (dashboardResult.Succeeded)
            {
                return View(dashboardResult.Data);
            }

            return View(new DashboardDto());
        }

        [HttpPost]
        public IActionResult ToggleTheme(string theme)
        {
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddYears(1),
                HttpOnly = false
            };
            Response.Cookies.Append("theme", theme, cookieOptions);
            return Json(new { success = true });
        }
    }
}
