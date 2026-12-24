import { useCallback, useEffect, useRef, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api } from '../api/istemci'
import { useTepsi } from '../baglam/tepsi'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import Tabldot from '../bilesenler/Tabldot'
import { gun, saat, siparisGunleri, tl } from '../yardimci/bicim'
import { useVeri } from '../yardimci/kancalar'

/** Sayfa açılırken tepsiyi menüyle karşılaştırır; çıkarılan ürünlerin adlarını döner. */
function useTepsiTazele() {
  const { kalemler, tazele } = useTepsi()
  const ilkKalemler = useRef(kalemler)
  const [cikarilan, setCikarilan] = useState([])

  useEffect(() => {
    let gecerli = true
    const getir = async (k) => {
      try {
        const urun = await api.urun(k.id)
        return [k.id, urun.satista ? urun : null]
      } catch (e) {
        return e.durum === 404 ? [k.id, null] : undefined
      }
    }
    Promise.all(ilkKalemler.current.map(getir)).then((sonuclar) => {
      if (!gecerli) return
      const guncel = new Map(sonuclar.filter(Boolean))
      tazele(guncel)
      setCikarilan(ilkKalemler.current.filter((k) => guncel.get(k.id) === null).map((k) => k.ad))
    })
    return () => {
      gecerli = false
    }
  }, [tazele])
  return cikarilan
}

export default function SiparisVer() {
  const tepsi = useTepsi()
  const git = useNavigate()
  const cikarilan = useTepsiTazele()
  const [gunler] = useState(siparisGunleri)
  const [tarih, setTarih] = useState(gunler[0])
  const [saatId, setSaatId] = useState(null)
  const [not, setNot] = useState('')
  const [hata, setHata] = useState('')
  const [gonderiliyor, setGonderiliyor] = useState(false)
  const { veri: saatler, hata: saatHatasi, yenile } = useVeri(useCallback(() => api.uygunluk(tarih), [tarih]))

  // Bugünün saatleri geçtiyse sayfa, kullanıcı gün seçmeden ilk uygun güne geçer.
  const gunSecildi = useRef(false)
  useEffect(() => {
    if (gunSecildi.current || !saatler?.length || saatler.some((s) => !s.engel)) return
    gunSecildi.current = true
    if (tarih === gunler[0] && gunler[1]) setTarih(gunler[1])
  }, [saatler, tarih, gunler])

  const secili = saatler?.find((s) => s.id === saatId && !s.engel)

  const gonder = async (e) => {
    e.preventDefault()
    setGonderiliyor(true)
    setHata('')
    try {
      const siparis = await api.siparisVer({
        teslimSaatiId: secili.id,
        teslimTarihi: tarih,
        not,
        kalemler: tepsi.kalemler.map((k) => ({ menuUrunuId: k.id, adet: k.adet })),
      })
      git(`/siparisler/${siparis.id}`, { replace: true })
      tepsi.bosalt()
    } catch (err) {
      setHata(err.message)
      setGonderiliyor(false)
      yenile() // Saat bu arada dolmuş olabilir.
    }
  }

  if (tepsi.kalemler.length === 0) {
    return (
      <section className="bos">
        <h1>Tepsiniz boş</h1>
        {cikarilan.length > 0 && <p>{cikarilan.join(', ')} artık satışta olmadığı için çıkarıldı.</p>}
        <p>Menüden ürün seçin, sonra teslim saatini belirleyin.</p>
        <Link to="/" className="dugme">Menüye git</Link>
      </section>
    )
  }

  return (
    <>
      <header className="baslik"><h1>Ne zaman alacaksınız?</h1></header>
      <form className="menu-duzen" onSubmit={gonder}>
        <div className="panel">
          <Bildirim>{hata || saatHatasi?.message}</Bildirim>
          <fieldset className="secim">
            <legend>Gün</legend>
            <div className="secim__gunler">
              {gunler.map((t) => (
                <label key={t}>
                  <input type="radio" name="gun" checked={t === tarih} onChange={() => { gunSecildi.current = true; setTarih(t) }} />
                  <span>{gun(t)}</span>
                </label>
              ))}
            </div>
          </fieldset>
          <fieldset className="secim">
            <legend>Teslim saati</legend>
            {saatler?.length === 0 && <p>Açık teslim saati yok.</p>}
            {saatler?.length > 0 && saatler.every((s) => s.engel) && <p>Bu gün için sipariş alınmıyor. Başka bir gün seçin.</p>}
            <div className="secim__saatler">
              {saatler?.map((s) => (
                <label key={s.id}>
                  <input type="radio" name="saat" required disabled={!!s.engel} checked={secili?.id === s.id} onChange={() => setSaatId(s.id)} />
                  <span>
                    <strong>{saat(s.baslangic)}-{saat(s.bitis)}</strong>
                    <small>{s.engel ?? `${s.kalan} kişilik yer var`}</small>
                  </span>
                </label>
              ))}
            </div>
          </fieldset>
          <Alan as="textarea" rows={2} etiket="Mutfağa not (isteğe bağlı)" maxLength={250} value={not} onChange={(e) => setNot(e.target.value)} />
        </div>
        <aside className="siparis-tepsisi" aria-label="Tepsiniz">
          {cikarilan.length > 0 && <Bildirim>{cikarilan.join(', ')} artık satışta olmadığı için çıkarıldı.</Bildirim>}
          <Tabldot />
          <p className="siparis-tutar"><strong className="fiyat fiyat--buyuk">{tl(tepsi.toplamTutar)}</strong> Ödeme teslimde yapılır.</p>
          <button className="dugme dugme--vurgu" disabled={!secili || gonderiliyor}>
            {secili ? `Saat ${saat(secili.baslangic)} için sipariş ver` : 'Önce teslim saati seçin'}
          </button>
          <Link to="/">Menüden ürün ekle</Link>
        </aside>
      </form>
    </>
  )
}
