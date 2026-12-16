using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace KafeteryaSiparis.Tests;

/// <summary>
/// API'yi JWT, yetkilendirme ve model doğrulama dâhil gerçek ara katmanlarıyla ayağa kaldırır.
/// KAFETERYA_TEST_DB tanımlıysa her test sınıfı o PostgreSQL sunucusunda kendi geçici veritabanını
/// kullanır (CI böyle çalışır); tanımlı değilse EF Core bellek içi sağlayıcısına düşer.
/// </summary>
public class ApiFabrikasi : WebApplicationFactory<Program>
{
    public const string YoneticiEposta = "yonetici@test.local";
    public const string YoneticiSifre = "Yonetici1234";

    public static readonly string? PostgresBaglantisi =
        Environment.GetEnvironmentVariable("KAFETERYA_TEST_DB") is { Length: > 0 } b ? b : null;

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static int _sayac = 20260000;
    private readonly string _dbAdi = $"kafeterya_test_{Guid.NewGuid():N}";

    public AyarlanabilirSaat Saat { get; } = new(AyarlanabilirSaat.CarsambaSabahi);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var baglanti = PostgresBaglantisi is null
            ? "Host=kullanilmiyor"
            : new NpgsqlConnectionStringBuilder(PostgresBaglantisi) { Database = _dbAdi }.ConnectionString;

        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", baglanti);
        builder.UseSetting("Jwt:Key", "yalnizca-testlerde-kullanilan-imza-anahtari");
        builder.UseSetting("Seed:YoneticiEposta", YoneticiEposta);
        builder.UseSetting("Seed:YoneticiSifre", YoneticiSifre);

        builder.ConfigureTestServices(servisler =>
        {
            servisler.Replace(ServiceDescriptor.Singleton<TimeProvider>(Saat));
            if (PostgresBaglantisi is not null) return;

            servisler.RemoveAll<DbContextOptions<AppDbContext>>();
            servisler.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            servisler.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_dbAdi)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        });
    }

    public override async ValueTask DisposeAsync()
    {
        if (PostgresBaglantisi is not null)
        {
            using var kapsam = Services.CreateScope();
            await kapsam.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
        }
        await base.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public static object KayitBilgisi(string? ogrenciNo = null, string? eposta = null, string ad = "Deniz", string sifre = "Ogrenci1234")
    {
        var no = ogrenciNo ?? Interlocked.Increment(ref _sayac).ToString();
        return new { ogrenciNo = no, ad, soyad = "Kaya", bolum = "Bilgisayar Mühendisliği", eposta = eposta ?? $"{no}@test.local", sifre };
    }

    public async Task<HttpClient> OgrenciAsync(string ad = "Deniz") =>
        await OturumAcAsync("/api/auth/kayit", KayitBilgisi(ad: ad));

    public async Task<HttpClient> YoneticiAsync() =>
        await OturumAcAsync("/api/auth/giris", new { eposta = YoneticiEposta, sifre = YoneticiSifre });

    private async Task<HttpClient> OturumAcAsync(string yol, object govde)
    {
        var istemci = CreateClient();
        var yanit = await istemci.PostAsJsonAsync(yol, govde);
        yanit.EnsureSuccessStatusCode();
        var oturum = await yanit.Content.ReadFromJsonAsync<OturumYaniti>(Json);
        istemci.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oturum!.Token);
        return istemci;
    }

    /// <summary>Örnek verideki saatlerle çakışmayan, verilen kapasitede bir teslim saati ekler.</summary>
    public async Task<TeslimSaatiYaniti> SaatEkleAsync(string baslangic, string bitis, int kapasite)
    {
        var yanit = await (await YoneticiAsync()).PostAsJsonAsync("/api/teslim-saatleri",
            new { baslangic, bitis, kapasite, aktif = true });
        yanit.EnsureSuccessStatusCode();
        return (await yanit.Content.ReadFromJsonAsync<TeslimSaatiYaniti>(Json))!;
    }
}

/// <summary>Satır kilidi gibi yalnızca gerçek PostgreSQL ile sınanabilen testler.</summary>
public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (ApiFabrikasi.PostgresBaglantisi is null)
            Skip = "KAFETERYA_TEST_DB tanımlı değil; bu test gerçek PostgreSQL ister.";
    }
}
