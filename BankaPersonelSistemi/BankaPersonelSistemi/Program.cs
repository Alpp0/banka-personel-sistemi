using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                return origin.StartsWith("http://localhost:") ||
                       origin.StartsWith("https://localhost:");
            })
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<BankaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("DefaultConnection bağlantı ayarı bulunamadı.")));

builder.Services.AddScoped<IMusteriService, MusteriService>();
builder.Services.AddScoped<IHesapService, HesapService>();
builder.Services.AddScoped<IHesapHareketService, HesapHareketService>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<IDovizIslemService, DovizIslemService>();
builder.Services.AddScoped<IPersonelService, PersonelService>();
builder.Services.AddScoped<ISubeService, SubeService>();
builder.Services.AddScoped<IUnvanService, UnvanService>();
builder.Services.AddScoped<IAuditService, AuditService>();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            message = exception?.Message ?? "Beklenmeyen bir sunucu hatası oluştu."
        });
    });
});

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BankaDbContext>();

    if (context.Database.CanConnect() && !context.Unvanlar.Any())
    {
        context.Unvanlar.AddRange(
            new Unvan { UnvanAdi = "Sistem Yöneticisi" },
            new Unvan { UnvanAdi = "Şube Müdürü" },
            new Unvan { UnvanAdi = "Operasyon Yetkilisi" },
            new Unvan { UnvanAdi = "Müşteri Temsilcisi" });

        context.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
