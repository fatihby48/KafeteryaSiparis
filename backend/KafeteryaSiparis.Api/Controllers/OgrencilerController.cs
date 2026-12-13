using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafeteryaSiparis.Api.Controllers;

[Route("api/ogrenciler")]
[Authorize]
public class OgrencilerController(OgrenciServisi servis) : TemelController
{
    [HttpGet]
    [Authorize(Policy = Politikalar.Yonetici)]
    public async Task<ActionResult<SayfaliSonuc<OgrenciYaniti>>> Listele([FromQuery] SayfaIstegi istek) =>
        Ok(await servis.ListeleAsync(istek));

    /// <summary>Öğrenci yalnızca kendi kaydını, yönetici herhangi bir kaydı görebilir.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OgrenciYaniti>> Getir(int id) =>
        ErisebilirMi(id) ? Yanit(await servis.GetirAsync(id)) : Forbid();

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, OgrenciGuncellemeIstegi istek) =>
        ErisebilirMi(id) ? BosYanit(await servis.GuncelleAsync(id, istek)) : Forbid();

    private bool ErisebilirMi(int id) => YoneticiMi || OgrenciId == id;
}
