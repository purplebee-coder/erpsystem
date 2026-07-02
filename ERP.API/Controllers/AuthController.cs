using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ERP.API.Services;
using ERP.Persistence.Identity;
using ERP.Shared.DTOs;
using ERP.Shared.Models;
using Asp.Versioning;

namespace ERP.API.Controllers
{
    [ApiVersion("1.0")]
    public class AuthController : BaseApiController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !user.IsActive)
            {
                return BadRequest(Result<TokenDto>.Failure("Invalid login attempt or inactive user."));
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if (!result.Succeeded)
            {
                return BadRequest(Result<TokenDto>.Failure("Invalid password."));
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.GenerateJwtToken(user, roles);

            var tokenDto = new TokenDto
            {
                Token = token,
                RefreshToken = Guid.NewGuid().ToString(),
                Email = user.Email,
                FullName = user.FullName,
                Role = roles.FirstOrDefault() ?? "Employee"
            };

            return Ok(Result<TokenDto>.Success(tokenDto, "Login successful."));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var userExist = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userExist != null)
            {
                return BadRequest(Result.Failure("Email already registered."));
            }

            var user = new ApplicationUser
            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
                FullName = registerDto.FullName,
                BranchId = registerDto.BranchId,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(Result.Failure(result.Errors.Select(e => e.Description).ToList()));
            }

            var role = !string.IsNullOrEmpty(registerDto.Role) ? registerDto.Role : "Employee";
            await _userManager.AddToRoleAsync(user, role);

            return Ok(Result.Success("User registered successfully."));
        }
    }
}
