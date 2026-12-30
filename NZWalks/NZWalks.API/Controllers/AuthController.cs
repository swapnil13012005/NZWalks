using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.tokenRepository = tokenRepository;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var user = new IdentityUser
            {
                UserName = request.Username,
                Email = request.Username
            };

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(error => error.Description));
            }

            const string defaultRole = "Reader";

            if (!await roleManager.RoleExistsAsync(defaultRole))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(defaultRole));

                if (!roleResult.Succeeded)
                {
                    await userManager.DeleteAsync(user);
                    return StatusCode(StatusCodes.Status500InternalServerError, "Could not create the default user role.");
                }
            }

            var addRoleResult = await userManager.AddToRoleAsync(user, defaultRole);

            if (!addRoleResult.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return StatusCode(StatusCodes.Status500InternalServerError, addRoleResult.Errors.Select(error => error.Description));
            }

            return Ok("User registered successfully. Please login.");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var user = await userManager.FindByEmailAsync(request.Username);

            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized("Username or password is incorrect.");
            }

            var roles = await userManager.GetRolesAsync(user);
            var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());

            return Ok(new LoginResponseDto { JwtToken = jwtToken });
        }
    }
}