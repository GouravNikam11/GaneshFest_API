//using System.Text;
//using FluentValidation;
//using GaneshFestivalAPI.Data;
//using GaneshFestivalAPI.Helpers;
//using GaneshFestivalAPI.Middleware;
//using GaneshFestivalAPI.Profiles;
//using GaneshFestivalAPI.Services.Implementations;
//using GaneshFestivalAPI.Services.Interfaces;
//using GaneshFestivalAPI.Validators;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllers();

//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ganesh Festival API", Version = "v1" });

//    // Add JWT authentication to Swagger
//    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
//        Name = "Authorization",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer"
//    });

//    c.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            Array.Empty<string>()
//        }
//    });

//    // Group endpoints by area
//    c.TagActionsBy(api =>
//    {
//        if (api.RelativePath?.StartsWith("api/admin") == true)
//            return new[] { "Admin" };
//        if (api.RelativePath?.StartsWith("api/advertiser") == true)
//            return new[] { "Advertiser" };
//        if (api.RelativePath?.StartsWith("api/public") == true)
//            return new[] { "Public" };
//        return new[] { "Auth" };
//    });
//});

//// Add Entity Framework Core
////builder.Services.AddDbContext<AppDbContext>(options =>
////    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//// Add Entity Framework Core with retry on transient failures
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("DefaultConnection"),
//        sqlOptions =>
//        {
//            sqlOptions.EnableRetryOnFailure(
//                maxRetryCount: 5, // retry up to 5 times
//                maxRetryDelay: TimeSpan.FromSeconds(10), // wait max 10 sec between retries
//                errorNumbersToAdd: null // can add SQL error numbers if you want specific handling
//            );
//        }
//    )
//);


//// Add AutoMapper
//builder.Services.AddAutoMapper(typeof(MappingProfile));

//// Add FluentValidation
//builder.Services.AddValidatorsFromAssemblyContaining<MandalCreateRequestValidator>();

//// Add JWT Authentication
//var jwtSettings = builder.Configuration.GetSection("Jwt");
//var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidateLifetime = true,
//        ValidateIssuerSigningKey = true,
//        ValidIssuer = jwtSettings["Issuer"],
//        ValidAudience = jwtSettings["Audience"],
//        IssuerSigningKey = new SymmetricSecurityKey(key)
//    };
//});

//// Add Authorization
//builder.Services.AddAuthorization();

//// Add Memory Cache
//builder.Services.AddMemoryCache();

//// Register Services
//builder.Services.AddScoped<JwtTokenGenerator>();
//builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IMandalService, MandalService>();
//builder.Services.AddScoped<IAdvertisementService, AdvertisementService>();
//builder.Services.AddScoped<IViewLikeService, ViewLikeService>();
//builder.Services.AddScoped<IFileStorage, LocalFileStorage>();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ganesh Festival API v1");
//        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
//    });
//}

//app.UseHttpsRedirection();

//// Add exception handling middleware
//app.UseMiddleware<ExceptionHandlingMiddleware>();

//// Configure static files for uploads
//var uploadRoot = builder.Configuration["UploadRoot"] ?? "uploads";
//var uploadPath = Path.Combine(app.Environment.ContentRootPath, uploadRoot);
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(uploadPath),
//    RequestPath = $"/{uploadRoot}"
//});

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//// Ensure upload directories exist
//var mandalsPath = Path.Combine(uploadPath, "Mandals");
//var advertisementsPath = Path.Combine(uploadPath, "Advertisements");
//Directory.CreateDirectory(mandalsPath);
//Directory.CreateDirectory(advertisementsPath);

//app.Run();



using System.Text;
using FluentValidation;
using GaneshFestivalAPI.Data;
using GaneshFestivalAPI.Helpers;
using GaneshFestivalAPI.Middleware;
using GaneshFestivalAPI.Profiles;
using GaneshFestivalAPI.Services.Implementations;
using GaneshFestivalAPI.Services.Interfaces;
using GaneshFestivalAPI.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ganesh Festival API", Version = "v1" });

    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
                }
            },
            Array.Empty<string>()
        }
    });

    // Group endpoints by area
    c.TagActionsBy(api =>
    {
        if (api.RelativePath?.StartsWith("api/admin") == true)
            return new[] { "Admin" };
        if (api.RelativePath?.StartsWith("api/advertiser") == true)
            return new[] { "Advertiser" };
        if (api.RelativePath?.StartsWith("api/public") == true)
            return new[] { "Public" };
        return new[] { "Auth" };
    });
});

// Add Entity Framework Core with retry on transient failures
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null
            );
        }
    )
);

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<MandalCreateRequestValidator>();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Add Authorization
builder.Services.AddAuthorization();

// Add Memory Cache
builder.Services.AddMemoryCache();

// Register Services
builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMandalService, MandalService>();
builder.Services.AddScoped<IAdvertisementService, AdvertisementService>();
builder.Services.AddScoped<IViewLikeService, ViewLikeService>();
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();

// Add CORS (Allow All)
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ganesh Festival API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

app.UseHttpsRedirection();

// Enable CORS before authentication
app.UseCors("AllowAll");

// Add exception handling middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure static files for uploads
var uploadRoot = builder.Configuration["UploadRoot"] ?? "uploads";
var uploadPath = Path.Combine(app.Environment.ContentRootPath, uploadRoot);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(uploadPath),
    RequestPath = $"/{uploadRoot}"
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure upload directories exist
var mandalsPath = Path.Combine(uploadPath, "Mandals");
var advertisementsPath = Path.Combine(uploadPath, "Advertisements");
Directory.CreateDirectory(mandalsPath);
Directory.CreateDirectory(advertisementsPath);

app.Run();

