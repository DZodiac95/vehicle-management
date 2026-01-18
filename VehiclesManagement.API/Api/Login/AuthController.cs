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

        public AuthController(JWTGenerator jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        public ActionResult<AuthResponse> Login(LoginRequest request)
        {
            if (request.Username != "zodiac" || request.Password != "123456")
                return Unauthorized();

            var token = _jwt.GenerateToken(Guid.NewGuid(), request.Username);

            return Ok(new AuthResponse(
                token,
                DateTime.UtcNow.AddMinutes(30)));
        }
    }
}
