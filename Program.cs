using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using ResolveX.Data;
using ResolveX.DTOs.Auth;
using ResolveX.Models;
using ResolveX.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure JWT Authentication
builder.Services

    // Register authentication services in the Dependency Injection container.
    .AddAuthentication(options =>
    {
        // Tell ASP.NET Core to use JWT Bearer authentication
        // to identify users from incoming requests.
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        // Tell ASP.NET Core to use JWT Bearer authentication
        // when an unauthenticated user accesses a protected API.
        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })

    // Configure the JWT Bearer handler to read and validate JWT tokens.
    .AddJwtBearer(options =>
    {
        // Define the rules that incoming JWT tokens must satisfy.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Verify that the token was created by the expected issuer.
            ValidateIssuer = true,

            // Verify that the token is intended for the expected audience.
            ValidateAudience = true,

            // Verify that the token has not expired.
            ValidateLifetime = true,

            // Verify that the token has a valid digital signature.
            ValidateIssuerSigningKey = true,

            // Get the expected issuer from User Secrets.
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            // Get the expected audience from User Secrets.
            ValidAudience = builder.Configuration["Jwt:Audience"],

            // Get the Base64-encoded secret key from User Secrets,
            // convert it into its original bytes,
            // and create a signing-key object for token validation.
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(
                    builder.Configuration["Jwt:Key"]!
                )
            )
        };
    });

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Define JWT Bearer authentication.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here."
    });

    // Apply JWT authentication requirement.
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddDbContext<ResolveXDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<ITicketAttachmentService, TicketAttachmentService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<ISlaPolicyService, SlaPolicyService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ResolveXDbContext>();

    var passwordService = scope.ServiceProvider
        .GetRequiredService<IPasswordService>();

    string adminEmail = "softwareadmin@resolvex.com";

    bool adminExists = await context.Users
        .AnyAsync(u => u.Email == adminEmail);

    if (!adminExists)
    {
        var admin = new User
        {
            FullName = "Software Administrator",
            Email = adminEmail,
            IsActive = true,
            IsSoftwareAdmin = true
        };

        admin.PasswordHash = passwordService.HashPassword(
            admin,
            "SoftwareAdmin@123"
        );

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

// Block users who must change their temporary password.
app.Use(async (context, next) =>
{
    var mustChangePassword = context.User
        .FindFirst("MustChangePassword")?.Value;

    bool isLoginApi =
      context.Request.Path.Equals(
          "/api/Auth/login",
          StringComparison.OrdinalIgnoreCase
      )
      && HttpMethods.IsPost(context.Request.Method);

    bool isChangePasswordApi =
        context.Request.Path.Equals(
            "/api/Auth/change-password",
            StringComparison.OrdinalIgnoreCase
        )
        && HttpMethods.IsPost(context.Request.Method);

    if (mustChangePassword == "true" &&
        !isLoginApi &&
        !isChangePasswordApi)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;

        await context.Response.WriteAsJsonAsync(new
        {
            message = "You must change your password before accessing other APIs."
        });

        return;
    }

    if (mustChangePassword == "true" && !isChangePasswordApi)
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;

        await context.Response.WriteAsJsonAsync(new
        {
            message = "You must change your password before accessing other APIs."
        });

        return;
    }

    await next();
});

app.UseAuthorization();

app.MapControllers();

app.Run();

