using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Implementations;
using Xunit;

namespace Rumos.RecipeHub.Tests;

public class AuthenticationTests
{
    [Fact]
    public void TokenServiceRejectsIncompleteSettings()
    {
        var service = new TokenService(new ConfigurationBuilder().Build());

        var exception = Assert.Throws<ArgumentException>(() => service.GenerateToken(SampleUser()));
        Assert.Equal("Complete the JwtSettings configuration.", exception.Message);
    }

    [Fact]
    public void TokenServiceRejectsANonPositiveLifetime()
    {
        var service = new TokenService(JwtSettings(0));

        var exception = Assert.Throws<ArgumentException>(() => service.GenerateToken(SampleUser()));
        Assert.Equal("Complete the JwtSettings configuration.", exception.Message);
    }

    [Fact]
    public void TokenContainsTheUserIdUsernameAndRole()
    {
        var service = new TokenService(JwtSettings(15));
        var token = service.GenerateToken(SampleUser());
        var decoded = new JwtSecurityTokenHandler().ReadJwtToken(token.AccessToken);

        Assert.Equal("42", decoded.Subject);
        Assert.Equal("student", decoded.Claims.Single(claim => claim.Type == "username").Value);
        Assert.Equal(AppRoles.User, decoded.Claims.Single(claim => claim.Type == "role").Value);
        Assert.True(Math.Abs((token.ExpiresAtUtc - DateTime.UtcNow).TotalMinutes - 15) < 0.1);
    }

    private static UserDto SampleUser()
    {
        return new UserDto
        {
            Id = 42,
            FullName = "Ana Silva",
            Username = "student",
            Role = AppRoles.User
        };
    }

    private static IConfiguration JwtSettings(int expirationInMinutes)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Key"] = Convert.ToBase64String(new byte[32]),
                ["JwtSettings:Issuer"] = "RecipeHub.Test",
                ["JwtSettings:Audience"] = "RecipeHub.TestApi",
                ["JwtSettings:ExpirationInMinutes"] = expirationInMinutes.ToString()
            })
            .Build();
    }
}
