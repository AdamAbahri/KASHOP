using KASHOP.BLL.Services;
using KASHOP.DAL.DTO.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthenticationUserService _authenticationUserService;

        public AccountController(IAuthenticationUserService authenticationUserService)
        {
            _authenticationUserService = authenticationUserService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody]RegisterRequest request)
        {
            var result = await _authenticationUserService.RegisterAsync(request);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest("User registration failed.");
            }
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody]LoginRequest request)
        {
            var result = await _authenticationUserService.LoginAsync(request);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest("Login failed.");
            }
        }
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery]ConfirmEmailRequest request)
        {
            var userConfirm = await _authenticationUserService.ConfirmEmailAsync(request);
            if (userConfirm)
            {
                return Content($"Email confirmed successfully for Id {request.UserId}/n with token {request.Token}.");
            }
            else
            {
                return Content($"Email confirmation failed for Id {request.UserId}.");
            }
        }
    }
}
