using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services
{
    public class AuthenticationUserService : IAuthenticationUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public AuthenticationUserService(UserManager<ApplicationUser> userManager,IEmailSender emailSender )
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user, request.Password);
            if(result.Succeeded)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                token = Uri.EscapeDataString(token); // Escape the token to make it URL-safe
                var confirmationLink = $"https://localhost:7269/api/Account/ConfirmEmail?token={token}&userId={user.Id}";
                Console.WriteLine(confirmationLink);
                await _emailSender.SendEmailAsync(request.Email, "Welcome to KASHOP", $"<h1>Thank you for registering with KASHOP!</h1><p>Use the following link to verify your email: <a href='{confirmationLink}'>Verify Email</a></p>");
                return new RegisterResponse
                {
                    Message = "User registered successfully.",
                    Errors = result.Errors.Select(e => e.Description).ToList()
                };
            }
            return new RegisterResponse { Message = "Error", Errors = result.Errors.Select(e => e.Description).ToList() };            
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                return new LoginResponse { Message = "Invalid Email." };
            }
            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                return new LoginResponse { Message = "Email not confirmed." };
            }

            var result = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!result)
            {
                return new LoginResponse { Message = "Invalid Password." };
            }

            return new LoginResponse { Message = "Login successful." };
        }
        public async Task<bool> ConfirmEmailAsync(ConfirmEmailRequest request)
        {
            Console.WriteLine($"ConfirmEmailAsync called with UserId: {request.UserId}, Token: {request.Token}");
            var user = await _userManager.FindByIdAsync(request.UserId);
            request.Token = Uri.UnescapeDataString(request.Token); // Unescape the token before using it
            if (user is null)
            {
                Console.WriteLine($"User is null");
                return false;
            }
            var result = await _userManager.ConfirmEmailAsync(user, request.Token);
            return result.Succeeded;
        }
    }
}
