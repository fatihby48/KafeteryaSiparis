using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace KafeteryaSiparis.Api.Common;

/// <summary>
/// Servislerin önceden göremediği eşzamanlılık hatalarını 409'a çevirir.
/// Diğer hatalar istemciye ayrıntı sızdırmadan 500 olarak döner.
/// </summary>
public class HataYakalayici(IProblemDetailsService problemler) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception hata, CancellationToken iptal)
    {
        var (kod, baslik, mesaj) = hata switch
        {
            DbUpdateConcurrencyException =>
                (409, "Çakışma", "Kayıt siz işlem yaparken değişti. Sayfayı yenileyip yeniden deneyin."),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
                (409, "Çakışma", "Aynı bilgilerle bir kayıt zaten var."),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation } } =>
                (409, "Çakışma", "Kayıt başka kayıtlarla ilişkili olduğu için işlem yapılamadı."),
            _ => (500, "Beklenmeyen hata", "Sunucuda beklenmeyen bir hata oluştu.")
        };

        context.Response.StatusCode = kod;
        return await problemler.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails { Status = kod, Title = baslik, Detail = mesaj }
        });
    }
}
