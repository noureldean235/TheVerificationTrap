using Microsoft.AspNetCore.Mvc; using TheVerificationTrap.DTOs; using TheVerificationTrap.Services;
namespace TheVerificationTrap.Controllers;
[ApiController][Route("api/auth")] public class AuthController:ControllerBase{private readonly AuthService auth;public AuthController(AuthService a)=>auth=a;
[HttpPost("register")]public IActionResult Register(RegisterRequest r){var(u,e)=auth.Register(r);return e!=null?BadRequest(new{message=e}):Ok(new{message="Registration successful. Verify your email to continue.",userId=u!.Id});}
[HttpPost("login")]public IActionResult Login(LoginRequest r){var(u,t,e)=auth.Login(r);return e!=null?Unauthorized(new{message=e}):Ok(new{token=t,user=new{u!.Id,u.Username,u.Email,u.Role,u.IsEmailVerified}});}}
