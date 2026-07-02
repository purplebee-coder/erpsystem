using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERP.Web.Services;
using ERP.Shared.DTOs;

namespace ERP.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _apiService;

        public AccountController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (Request.Cookies.ContainsKey("jwt_token"))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await _apiService.PostAsync<TokenDto, LoginDto>("auth/login", loginDto);
            if (result.Succeeded)
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    Expires = DateTime.UtcNow.AddHours(2)
                };
                Response.Cookies.Append("jwt_token", result.Data.Token, cookieOptions);
                Response.Cookies.Append("user_role", result.Data.Role);
                Response.Cookies.Append("user_name", result.Data.FullName);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, result.Message ?? "Invalid credentials.");
            return View(loginDto);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt_token");
            Response.Cookies.Delete("user_role");
            Response.Cookies.Delete("user_name");
            return RedirectToAction("Login");
        }
    }
}
