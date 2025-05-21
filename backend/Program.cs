using backend.Models.CustomTypes;
using club_backend.Data;
using club_backend.Services;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Npgsql;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<EmailService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<VerificationCodeService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
    options.AddPolicy(name: "SpecificOrigin",
                      policy  =>
                      {
                          policy.WithOrigins("http://localhost:5144", "https://localhost:5144")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});


NpgsqlConnection.GlobalTypeMapper.MapEnum<ServiceClass>();
NpgsqlConnection.GlobalTypeMapper.MapEnum<UserPermission>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
                      npgsqlOptions =>
                      {
                          npgsqlOptions.MapEnum<ServiceClass>("service_class");
                          npgsqlOptions.MapEnum<UserPermission>("user_permission");
                      });
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("SpecificOrigin");
app.UseAuthorization();
app.UseSession();

app.UseDefaultFiles();  
app.UseStaticFiles();    

app.MapFallbackToFile("index.html");

app.MapControllers();

app.Run();