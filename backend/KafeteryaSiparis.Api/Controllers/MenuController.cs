using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafeteryaSiparis.Api.Controllers;

[Route("api/menu")]
public class MenuController(MenuServisi servis) : TemelController
{
    /// <summary>Arama, filtreleme, sıralama ve sayfalama destekli menü listesi. Herkese açık.</summary>
    [HttpGet]
    public async Task<ActionResult<SayfaliSonuc<MenuUrunuYaniti>>> Listele([FromQuery] MenuFiltresi filtre) =>
        Ok(await servis.ListeleAsync(filtre));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MenuUrunuYaniti>> Getir(int id) => Yanit(await servis.GetirAsync(id));

    [HttpPost]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<ActionResult<MenuUrunuYaniti>> Ekle(MenuUrunuIstegi istek)
    {
        var sonuc = await servis.EkleAsync(istek);
        return sonuc.Basarili ? CreatedAtAction(nameof(Getir), new { id = sonuc.Veri!.Id }, sonuc.Veri) : Hata(sonuc);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<IActionResult> Guncelle(int id, MenuUrunuIstegi istek) =>
        BosYanit(await servis.GuncelleAsync(id, istek));

    /// <summary>Yalnızca satışta olma durumunu değiştirir.</summary>
    [HttpPatch("{id:int}/satis")]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<ActionResult<MenuUrunuYaniti>> SatisDurumu(int id, SatisDurumuIstegi istek) =>
        Yanit(await servis.SatisDurumuAsync(id, istek.Satista!.Value));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<IActionResult> Sil(int id) => BosYanit(await servis.SilAsync(id));
}
