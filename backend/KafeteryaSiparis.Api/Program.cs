using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using Microsoft.EntityFrameworkCore;

// Gizli bilgiler (bağlantı dizesi, JWT anahtarı, yönetici şifresi) .env dosyasından
// veya ortam değişkenlerinden okunur; kaynak koda ve appsettings.json'a yazılmaz.
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
    DotEnv.Yukle(Directory.GetCurrentDirectory());

var builder = WebApplication.CreateBuilder(args);

var baglanti = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(baglanti))
    throw new InvalidOperationException("ConnectionStrings:Default tanımlı değil. .env.example dosyasını .env olarak kopyalayın.");

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(baglanti));
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapControllers();
app.Run();
