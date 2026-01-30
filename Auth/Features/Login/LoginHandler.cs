using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Auth.Domain.Aggregates;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shared.Core.Abstractions;

namespace Auth.Features.Login;

public class LoginHandler(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return new Result<LoginResponse>(Error.Unauthorized("Invalid email or password."));
        }

        var jwtSettings = configuration.GetSection("JwtSettings");
        var expiration = DateTime.UtcNow.AddMinutes(
            Convert.ToDouble(jwtSettings["ExpirationMinutes"])
        );

        var token = GenerateJwtToken(user, expiration, jwtSettings);

        var response = new LoginResponse(token, user.Email!, user.FullName, expiration);

        return new Result<LoginResponse>(response);
    }

    private string GenerateJwtToken(
        ApplicationUser user,
        DateTime expiration,
        IConfigurationSection jwtSettings
    )
    {
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));
        var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
