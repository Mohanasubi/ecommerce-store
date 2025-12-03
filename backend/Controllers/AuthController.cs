using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;

        public AuthController(UserService userService,AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userService.GetUserByEmailAsync(request.Email);
            
           
            if (user == null)
            {
                return BadRequest(new { message = "User doesn't exists" });
            }

            Console.WriteLine($"User Found: {user.Email}");
            Console.WriteLine($"Entered Password: {request.Password}");
            Console.WriteLine($"Stored Password: {user.Password}");

            if (user == null || !_authService.VerifyPassword(request.Password, user.Password))
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }
            // Generate JWT token
            var token = _authService.GenerateJwtToken(user);
            return Ok(new { token,  name = user.FirstName, user.LastName, user.Email }); ;


        }

      

        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest signupRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userService.GetUserByEmailAsync(signupRequest.Email);
            if (user != null)
            {
                return BadRequest(new { message = "User already exists" });
            }

            var newUser = new User
            {
                FirstName = signupRequest.FirstName,
                LastName = signupRequest.LastName,
                Email = signupRequest.Email,
                Password = _authService.HashPassword(signupRequest.Password)
            };

            await _userService.AddUserAsync(newUser);

            return Ok(new
            {
                message = "Signup successful",
                data = new { newUser.FirstName, newUser.LastName, newUser.Email }
            });
        }


    }
}
