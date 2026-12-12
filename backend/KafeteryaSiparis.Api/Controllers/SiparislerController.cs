using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafeteryaSiparis.Api.Controllers;

[Route("api/siparisler")]
[Authorize]
public class SiparislerController(SiparisServisi servis) : TemelController
{
    /// <summary>Öğrenci kendi siparişlerini, yönetici tüm siparişleri görür.</summary>
    [HttpGet]
    public async Task<ActionResult<SayfaliSonuc<SiparisYaniti>>> Listele([FromQuery] SiparisFiltresi filtre)
    {
        if (!YoneticiMi && OgrenciId is null) return Forbid();
        return Ok(await servis.ListeleAsync(filtre, YoneticiMi ? null : OgrenciId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SiparisYaniti>> Getir(int id)
    {
        if (!YoneticiMi && OgrenciId is null) return Forbid();
        return Yanit(await servis.GetirAsync(id, YoneticiMi ? null : OgrenciId));
    }

    [HttpPost]
    [Authorize(Policy = Politikalar.Ogrenci)]
    public async Task<ActionResult<SiparisYaniti>> Olustur(SiparisIstegi istek)
    {
        var sonuc = await servis.OlusturAsync(OgrenciId!.Value, istek);
        return sonuc.Basarili ? CreatedAtAction(nameof(Getir), new { id = sonuc.Veri!.Id }, sonuc.Veri) : Hata(sonuc);
    }

    /// <summary>Siparişi bir sonraki aşamaya geçirir veya iptal eder.</summary>
    [HttpPatch("{id:int}/durum")]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<ActionResult<SiparisYaniti>> DurumDegistir(int id, SiparisDurumIstegi istek) =>
        Yanit(await servis.DurumDegistirAsync(id, istek.Durum!.Value));

    /// <summary>Öğrencinin kendi siparişini iptal etmesi.</summary>
    [HttpPatch("{id:int}/iptal")]
    [Authorize(Policy = Politikalar.Ogrenci)]
    public async Task<ActionResult<SiparisYaniti>> IptalEt(int id) =>
        Yanit(await servis.IptalEtAsync(id, OgrenciId!.Value));
}
