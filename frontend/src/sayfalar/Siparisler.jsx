import { useCallback, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/istemci'
import { useOturum } from '../baglam/oturum'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import Durum from '../bilesenler/Durum'
import DurumDugmeleri from '../bilesenler/DurumDugmeleri'
import Sayfalama from '../bilesenler/Sayfalama'
import { DURUMLAR, gun, saat, tl } from '../yardimci/bicim'
import { useVeri } from '../yardimci/kancalar'
import { useArama, useFiltre } from '../yardimci/useFiltre'

const FILTRELER = ['ara', 'tarih', 'durum', 'teslimSaatiId', 'sayfa']

/** Öğrenci kendi siparişlerini, yönetici tüm siparişleri görür; ayrımı API yapar. */
export default function Siparisler() {
  const { yoneticiMi } = useOturum()
  const { parametreler, degistir, temizle, sayfa } = useFiltre()
  const arama = useArama(parametreler, degistir)
  const [islemHatasi, setIslemHatasi] = useState('')

  const sorgu = parametreler.toString()
  const { veri, hata, yenile } = useVeri(
    useCallback(() => {
      const p = new URLSearchParams(sorgu)
      return api.siparisler({ ...Object.fromEntries(FILTRELER.map((f) => [f, p.get(f)])), sayfaBoyutu: 10 })
    }, [sorgu]),
  )
  const { veri: saatler } = useVeri(api.saatler)

  return (
    <>
      <header className="baslik">
        <h1>{yoneticiMi ? 'Siparişler' : 'Siparişlerim'}</h1>
        {yoneticiMi && <button type="button" className="dugme dugme--acik" onClick={yenile}>Yenile</button>}
      </header>
      <search>
        <form className="filtre filtre--siparis" onSubmit={(e) => e.preventDefault()}>
          {yoneticiMi && <Alan etiket="Öğrenci ara" placeholder="Ad veya numara" {...arama} />}
          <Alan etiket="Teslim günü" type="date" value={parametreler.get('tarih') ?? ''} onChange={(e) => degistir('tarih', e.target.value)} />
          <Alan as="select" etiket="Durum" value={parametreler.get('durum') ?? ''} onChange={(e) => degistir('durum', e.target.value)}>
            <option value="">Tümü</option>
            {Object.entries(DURUMLAR).map(([kod, ad]) => <option key={kod} value={kod}>{ad}</option>)}
          </Alan>
          <Alan as="select" etiket="Teslim saati" value={parametreler.get('teslimSaatiId') ?? ''} onChange={(e) => degistir('teslimSaatiId', e.target.value)}>
            <option value="">Tümü</option>
            {saatler?.map((s) => <option key={s.id} value={s.id}>{saat(s.baslangic)}-{saat(s.bitis)}</option>)}
          </Alan>
        </form>
      </search>
      <Bildirim>{hata?.message ?? islemHatasi}</Bildirim>

      {veri?.toplamKayit === 0 && (
        <section className="bos panel">
          {sorgu ? (
            <>
              <h2>Bu filtrelere uyan sipariş yok</h2>
              <button type="button" className="dugme" onClick={temizle}>Filtreleri temizle</button>
            </>
          ) : (
            <>
              <h2>Henüz sipariş yok</h2>
              {!yoneticiMi && <Link to="/" className="dugme">İlk tepsinizi doldurun</Link>}
            </>
          )}
        </section>
      )}
      <ul className="siparis-liste">
        {veri?.kayitlar.map((s) => (
          <li key={s.id} className="panel">
            <article>
              <p className="siparis-liste__saat">{saat(s.teslimBaslangic)}</p>
              <div>
                <h2><Link to={`/siparisler/${s.id}`}>{yoneticiMi ? s.ogrenciAdSoyad : gun(s.teslimTarihi)}</Link></h2>
                <p>{yoneticiMi ? `${gun(s.teslimTarihi)}, sıra no ${s.siraNo}` : `Sıra no ${s.siraNo}`}</p>
                <p>{s.kalemler.map((k) => `${k.adet} ${k.urunAdi}`).join(', ')}</p>
                {yoneticiMi && s.not && <p><strong>Not:</strong> {s.not}</p>}
              </div>
              <div className="siparis-liste__yan">
                <Durum durum={s.durum} />
                <strong className="fiyat">{tl(s.toplamTutar)}</strong>
              </div>
            </article>
            {yoneticiMi && <DurumDugmeleri siparis={s} bitince={yenile} hataOlunca={setIslemHatasi} />}
          </li>
        ))}
      </ul>
      {veri && <Sayfalama sayfa={sayfa} toplamSayfa={veri.toplamSayfa} degistir={(n) => degistir('sayfa', n > 1 ? String(n) : '')} />}
    </>
  )
}
