using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManagementAPI.Data;
using TaskManagementAPI.Models;
using TaskManagementAPI.Services;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController(AppDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public IActionResult Register(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return Ok("User registered");
    }

    //this is for postman login

    //[HttpPost("login")]
    //public IActionResult Login(User login)
    //{
    //    var user = _context.Users
    //        .FirstOrDefault(x => x.Username == login.Username && x.Password == login.Password);

    //    if (user == null)
    //        return Unauthorized("Invalid credentials");

    //    var token = _jwtService.GenerateToken(user);

    //    return Ok(new { token });
    //}

    //this is for swagger login

    [HttpPost("login")]
    public IActionResult Login(User login)
    {
        var user = _context.Users
            .FirstOrDefault(x => x.Username == login.Username && x.Password == login.Password);

        if (user == null)
            return Unauthorized("Invalid credentials");

        var token = _jwtService.GenerateToken(user);

        return Ok(new { token });
    }
}