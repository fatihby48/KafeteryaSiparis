using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafeteryaSiparis.Api.Controllers;

[Route("api/teslim-saatleri")]
public class TeslimSaatleriController(TeslimSaatiServisi servis) : TemelController
{
    /// <summary>Tanımlı tüm teslim saatleri (kapalı olanlar dâhil).</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TeslimSaatiYaniti>>> Listele() => Ok(await servis.ListeleAsync());

    /// <summary>Bir gün için açık saatler, kalan kapasite ve varsa sipariş engeli.</summary>
    [HttpGet("uygunluk/{tarih}")]
    public async Task<ActionResult<IReadOnlyList<TeslimSaatiUygunlugu>>> Uygunluk(DateOnly tarih) =>
        Ok(await servis.UygunlukAsync(tarih));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeslimSaatiYaniti>> Getir(int id) => Yanit(await servis.GetirAsync(id));

    [HttpPost]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<ActionResult<TeslimSaatiYaniti>> Ekle(TeslimSaatiIstegi istek)
    {
        var sonuc = await servis.EkleAsync(istek);
        return sonuc.Basarili ? CreatedAtAction(nameof(Getir), new { id = sonuc.Veri!.Id }, sonuc.Veri) : Hata(sonuc);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<IActionResult> Guncelle(int id, TeslimSaatiIstegi istek) =>
        BosYanit(await servis.GuncelleAsync(id, istek));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<IActionResult> Sil(int id) => BosYanit(await servis.SilAsync(id));
}
