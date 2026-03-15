using AutoMapper;
using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly AuthRepository repository;
        private readonly IMapper mapper;

        public AuthController(IConfiguration configuration, AuthRepository repository, IMapper mapper)
        {
            this.configuration = configuration;
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(RegisterDTO), 200)]
        public async Task<IActionResult> Register(RegisterDTO request)
        {
            var user = this.mapper.Map<User>(request);

            var result = await this.repository.CreateUserAsync(user, request.Password);

            if (result == 0)
            {
                return BadRequest("A user with this email already exists or failed to create user.");
            }

            return Ok();
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginDTO), 200)]
        public async Task<IActionResult> Login(LoginDTO request)
        {
            var user = await this.repository.GetUserByEmailAsync(request.Email);

            if (user == null || !this.repository.VerifyPassword(request.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = this.GenerateJwtToken(user.Email, user.Role);
            return Ok(new { token });
        }

        [Authorize]
        [HttpGet("get_my_role")]
        [ProducesResponseType(typeof(RoleDTO), 200)]
        public async Task<ActionResult<RoleDTO>> GetMyRole()
        {
            var email = User.Identity?.Name;
            if (email == null)
            {
                return Unauthorized();
            }

            var user = await this.repository.GetUserByEmailAsync(email);
            if (user == null)
            {
                return NotFound();
            }

            var roleDto = this.mapper.Map<RoleDTO>(user);
            return Ok(roleDto);
        }

        private string GenerateJwtToken(string email, UserRole role)
        {
            var jwtSettings = this.configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.Role, role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15), 
                signingCredentials: creds
            );


            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
