using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Rumos.RecipeHub.IoC;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.WebAPI.ExceptionHandling;
using Rumos.RecipeHub.WebAPI.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddRecipeHubServices(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserResolverService, UserResolverService>();

var keyText = builder.Configuration["JwtSettings:Key"]
    ?? throw new InvalidOperationException("Complete the JwtSettings configuration.");
var keyBytes = Convert.FromBase64String(keyText);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException("The JWT key needs to be at least 32 random bytes.");
}

if (string.IsNullOrWhiteSpace(builder.Configuration["JwtSettings:Issuer"])
    || string.IsNullOrWhiteSpace(builder.Configuration["JwtSettings:Audience"])
    || builder.Configuration.GetValue<int>("JwtSettings:ExpirationInMinutes") <= 0)
{
    throw new InvalidOperationException("Complete the JwtSettings configuration.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "name",
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var subject = context.Principal?.FindFirst("sub")?.Value;

                if (!int.TryParse(subject, out var id) || id <= 0)
                {
                    context.Fail("A valid user ID is required.");
                    return;
                }

                var accountRoles = context.HttpContext.RequestServices.GetRequiredService<IAccountRoleService>();
                var access = await accountRoles.GetAccessAsync(id);

                if (access is null
                    || string.IsNullOrWhiteSpace(access.Role)
                    || context.Principal?.Identity is not ClaimsIdentity identity)
                {
                    context.Fail("A valid user ID is required.");
                    return;
                }

                if (access.IsBlocked)
                {
                    context.HttpContext.Items["BlockedAccount"] = true;
                    context.Fail("User is blocked.");
                    return;
                }

                var roleClaims = identity.FindAll(identity.RoleClaimType)
                    .Concat(identity.FindAll("role"))
                    .Distinct()
                    .ToList();

                foreach (var claim in roleClaims)
                {
                    identity.RemoveClaim(claim);
                }

                identity.AddClaim(new Claim("role", access.Role));

                if (!string.Equals(identity.RoleClaimType, "role", StringComparison.Ordinal))
                {
                    identity.AddClaim(new Claim(identity.RoleClaimType, access.Role));
                }
            },
            OnChallenge = async context =>
            {
                if (!context.HttpContext.Items.ContainsKey("BlockedAccount") || context.Response.HasStarted)
                {
                    return;
                }

                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "User is blocked."
                });
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseExceptionHandler();

if (!IsDesignTime())
{
    app.Services.Seed();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

static bool IsDesignTime()
{
    return AppDomain.CurrentDomain.GetAssemblies().Any(assembly =>
        string.Equals(assembly.GetName().Name, "Microsoft.EntityFrameworkCore.Design", StringComparison.Ordinal));
}
