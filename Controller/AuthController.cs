using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using exam10.DTOs;
using exam10.Interfaces;
using exam10.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace exam10.Controller;
[ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly IEmailSender _emailSender;


        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtService jwtService,
            IEmailSender emailSender)

        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
             _emailSender = emailSender;

        }
             [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            // Роли пешфарз
            await _userManager.AddToRoleAsync(user, "User");

            return Ok(new
            {
                Message = "User registered successfully."
            });
        }
         [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return Unauthorized("Email or password is incorrect.");

            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                dto.Password,
                false);

            if (!result.Succeeded)
                return Unauthorized("Email or password is incorrect.");

            var token = await _jwtService.GenerateToken(user);

            return Ok(new
            {
                Token = token
            });
        }
        [HttpPost("forgot-password")]
public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
{
    var user = await _userManager.FindByEmailAsync(dto.Email);

    if (user == null)
        return BadRequest("User not found.");

    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

    var message = $@"
Reset Password

Email : {user.Email}

Token :

{token}
";

    await _emailSender.SendEmailAsync(
        user.Email!,
        "Reset Password",
        message);

    return Ok(new
    {
        Message = "Reset token generated successfully."
    });
}
[HttpPost("reset-password")]
public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
{
    var user = await _userManager.FindByEmailAsync(dto.Email);

    if (user == null)
        return BadRequest("User not found.");

    var result = await _userManager.ResetPasswordAsync(
        user,
        dto.Token,
        dto.NewPassword);

    if (!result.Succeeded)
        return BadRequest(result.Errors);

    return Ok(new
    {
        Message = "Password reset successfully."
    });
}
}