using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OracleApi.Repositories;
using OracleApi.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// =======================
//      Dependency Injection
// =======================

// OracleService يجب أن يكون Scoped لأن فيه اتصالات DB
builder.Services.AddScoped<OracleService>();

// AuthService مرتبط بعمليات تسجيل الدخول → Scoped
builder.Services.AddScoped<AuthService>();

// UserRepository → Scoped (كل طلب HTTP يحصل على نسخة جديدة)
builder.Services.AddScoped<UserRepository>();

// ClientRepository → Scoped بدل Singleton
builder.Services.AddScoped<ClientRepository>();

builder.Services.AddControllers();

// =======================
//        Swagger
// =======================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Oracle API",
        Version = "v1"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = JwtBearerDefaults.AuthenticationScheme
        }
    };

    c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            securityScheme,
            Array.Empty<string>()
        }
    });
});
// =======================
//        JWT Auth
// =======================
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)
        )
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanReadClients", policy =>
        policy.RequireRole("ADMIN", "STATISTICS", "SERVICES"));
});

// =======================
//         CORS
// =======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// =======================
//    Middleware Order
// =======================

// أولًا تشغيل الملفات الثابتة
app.UseDefaultFiles();
app.UseStaticFiles();

// CORS
app.UseCors("AllowAll");

// Swagger في التطوير فقط
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Oracle API v1");
        c.RoutePrefix = "swagger";
    });
}

// HTTPS
app.UseHttpsRedirection();

// Authentication → Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

app.Run();


// ===== Record for example endpoint =====
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
