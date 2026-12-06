using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KafeteryaSiparis.Api.Data;

/// <summary>
/// "dotnet ef" komutlarının uygulamayı başlatmadan çalışabilmesi için. Migration üretmek
/// veritabanına bağlanmaz; "database update" ConnectionStrings__Default değişkenini kullanır.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var baglanti = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
                       ?? "Host=localhost;Database=kafeterya;Username=postgres";
        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(baglanti).Options);
    }
}
