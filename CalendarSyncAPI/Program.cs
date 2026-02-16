using Microsoft.EntityFrameworkCore;
using Serilog;
using CalendarSyncAPI.Data;
using CalendarSyncAPI.Data.Repositories;
using CalendarSyncAPI.Services;
using CalendarSyncAPI.Utilities;
using CalendarSyncAPI.BackgroundServices;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, lc) =>
{
    lc.ReadFrom.Configuration(ctx.Configuration);
    lc.Enrich.FromLogContext();
    lc.WriteTo.Console();
});

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Repositories
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();

// Services
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
if (!string.IsNullOrEmpty(builder.Configuration["Encryption:Key"]))
    builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
else
    builder.Services.AddSingleton<IEncryptionService, EncryptionServiceStub>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// CORS (allow Angular dev server)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyMethod().AllowAnyHeader();
    });
});

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Calendar Sync API", Version = "v1" });
});

// Background service (optional for Phase 1 - can disable until sync is implemented)
// builder.Services.AddHostedService<SyncBackgroundService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Calendar Sync API v1"));
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
