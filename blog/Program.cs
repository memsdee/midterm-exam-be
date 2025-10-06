using blog.Common.Configuration;
using blog.Models;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
var adminAccount = builder.Configuration.GetSection("AccountAdminSettings");

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection("JwtSettings")).ValidateDataAnnotations().ValidateOnStart();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "midterm-exam", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "bearer",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddDbContext<blogContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o =>
{
    o.Password.RequireDigit = false;              
    o.Password.RequiredLength = 1;               
    o.Password.RequireNonAlphanumeric = false;    
    o.Password.RequireUppercase = false;         
    o.Password.RequireLowercase = false;      
    o.Password.RequiredUniqueChars = 1;
})
    .AddEntityFrameworkStores<blogContext>()
    .AddDefaultTokenProviders();
builder.Services.AddMediatR(cfg =>cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddAuthentication(o=>
{
    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(jwtOptions =>
        {
            jwtOptions.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
                RoleClaimType = ClaimTypes.Role,
                ValidIssuer = jwtSettings.Issuer,
            };

        });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("admin", p => p.RequireClaim(ClaimTypes.Role, "admin"));
    o.AddPolicy("user", p => p.RequireClaim(ClaimTypes.Role, new[] { "user", "admin" }));
});
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync("admin")) await roleManager.CreateAsync(new IdentityRole("admin"));
                 if (!await roleManager.RoleExistsAsync("user")) await roleManager.CreateAsync(new IdentityRole("user"));

        var adminUser = await userManager.FindByEmailAsync(adminAccount["Email"]);
        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminAccount["UserName"],
                Email = adminAccount["Email"],
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, adminAccount["Password"]);

            if (result.Succeeded) await userManager.AddToRoleAsync(adminUser, "admin");
        }

    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
