using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Api.Helpers;
using TaskManagement.Infrastructure.Identity;

namespace TaskManagement.Api.Extensions;

public static class JwtConfigurationExtensions
{
    public static JwtSettings ValidateJwtSettings(this JwtSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Key) || settings.Key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key must be at least 32 characters. Configure it via User Secrets (development) or environment variables (production).");
        }

        if (settings.Key.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Jwt:Key placeholder detected. Set a real secret via User Secrets or environment variables.");
        }

        if (string.IsNullOrWhiteSpace(settings.Issuer) || string.IsNullOrWhiteSpace(settings.Audience))
        {
            throw new InvalidOperationException("Jwt:Issuer and Jwt:Audience must be configured.");
        }

        return settings;
    }

    public static JwtBearerOptions ConfigureJwtBearer(this JwtBearerOptions options, JwtSettings jwtSettings)
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                var message = string.IsNullOrWhiteSpace(context.ErrorDescription)
                    ? "Authentication required. Provide a valid Bearer token."
                    : context.ErrorDescription;
                await ErrorResponseWriter.WriteAsync(context.Response, StatusCodes.Status401Unauthorized, message);
            },
            OnForbidden = async context =>
            {
                await ErrorResponseWriter.WriteAsync(
                    context.Response,
                    StatusCodes.Status403Forbidden,
                    "You do not have permission to access this resource.");
            },
            OnAuthenticationFailed = async context =>
            {
                context.NoResult();
                await ErrorResponseWriter.WriteAsync(
                    context.Response,
                    StatusCodes.Status401Unauthorized,
                    "Invalid or expired token.");
            }
        };

        return options;
    }
}
