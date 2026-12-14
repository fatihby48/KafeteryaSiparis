using System.Text;
using System.Text.Json.Serialization;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Models;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// Gizli bilgiler (bağlantı dizesi, JWT anahtarı, yönetici şifresi) .env dosyasından
// veya ortam değişkenlerinden okunur; kaynak koda ve appsettings.json'a yazılmaz.
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
    DotEnv.Yukle(Directory.GetCurrentDirectory());

var builder = WebApplication.CreateBuilder(args);

var baglanti = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(baglanti))
    throw new InvalidOperationException("ConnectionStrings:Default tanımlı değil. .env.example dosyasını .env olarak kopyalayın.");

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtAyarlari>() ?? new JwtAyarlari();
if (jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key en az 32 karakter olmalı.");

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(baglanti));
builder.Services.Configure<JwtAyarlari>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<TokenServisi>();
builder.Services.AddScoped<AuthServisi>();
builder.Services.AddScoped<MenuServisi>();
builder.Services.AddScoped<TeslimSaatiServisi>();
builder.Services.AddScoped<SiparisServisi>();
builder.Services.AddScoped<OgrenciServisi>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<KafeteryaTakvimi>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.FromMinutes(1),
        RoleClaimType = TokenServisi.RolClaim,
        NameClaimType = "sub"
    };
});
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Politikalar.Yonetici, p => p.RequireRole(Roller.Yonetici))
    .AddPolicy(Politikalar.Ogrenci, p => p.RequireRole(Roller.Ogrenci));

builder.Services.AddControllers(o =>
    {
        // Sorgu dizesi ve JSON dönüşüm hatalarının varsayılan İngilizce iletileri yerine.
        var iletiler = o.ModelBindingMessageProvider;
        iletiler.SetAttemptedValueIsInvalidAccessor((deger, _) => $"'{deger}' geçerli bir değer değil.");
        iletiler.SetNonPropertyAttemptedValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
        iletiler.SetValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
        iletiler.SetUnknownValueIsInvalidAccessor(_ => "Geçerli bir değer değil.");
        iletiler.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi gerekli.");
    })
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.AllowInputFormatterExceptionMessages = false;
    });
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<HataYakalayici>();

var kokenler = (builder.Configuration["Cors:Origins"] ?? "")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(kokenler).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

await VeriTohumu.UygulaAsync(app);

app.UseExceptionHandler();
app.UseStatusCodePages(); // Gövdesiz 401/403/404 yanıtları da ProblemDetails olarak döner.

app.Use(async (context, sonraki) =>
{
    var basliklar = context.Response.Headers;
    basliklar.XContentTypeOptions = "nosniff";
    basliklar.XFrameOptions = "DENY";
    basliklar["Referrer-Policy"] = "no-referrer";
    basliklar.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
    await sonraki();
});

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

// Testlerde WebApplicationFactory<Program> ile erişilebilmesi için.
public partial class Program;
