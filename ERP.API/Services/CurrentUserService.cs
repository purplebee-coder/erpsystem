using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using ERP.Application.Interfaces;

namespace ERP.API.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string UserId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "System";
        public string Username => _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "System";
    }
}
