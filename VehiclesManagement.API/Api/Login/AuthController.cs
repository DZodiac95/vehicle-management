using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Generator;
using VehiclesManagement.Contract.Requests.Login;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Login
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly JWTGenerator _jwt;
        private readonly IConfiguration _configuration;

        public AuthController(JWTGenerator jwt, IConfiguration configuration)
        {
            _jwt = jwt;
            _configuration = configuration;
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<AuthResponse> Login(LoginRequest request)
        {
            var loginCredentials = _configuration.GetSection("LoginCredentials");
            if (request.Username != loginCredentials["Username"] || request.Password != loginCredentials["Password"])
                return Unauthorized();

            var token = _jwt.GenerateToken(Guid.NewGuid(), request.Username);

            return Ok(new AuthResponse(
                token,
                DateTime.UtcNow.AddMinutes(30)));
        }
    }
}
