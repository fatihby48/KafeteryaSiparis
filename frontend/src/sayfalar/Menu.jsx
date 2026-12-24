import { useCallback, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/istemci'
import { useOturum } from '../baglam/oturum'
import { useTepsi } from '../baglam/tepsi'
import AdetSecici from '../bilesenler/AdetSecici'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import Sayfalama from '../bilesenler/Sayfalama'
import Tabldot from '../bilesenler/Tabldot'
import { KATEGORILER, tl } from '../yardimci/bicim'
import { useVeri } from '../yardimci/kancalar'
import { useArama, useFiltre } from '../yardimci/useFiltre'

const FILTRELER = ['ara', 'kategori', 'vejetaryen', 'satista', 'enCokFiyat', 'sirala']

export default function Menu() {
  const { yoneticiMi } = useOturum()
  const { toplamAdet, toplamTutar } = useTepsi()
  const { parametreler, degistir, temizle, sayfa } = useFiltre()
  const arama = useArama(parametreler, degistir)
  const [islemHatasi, setIslemHatasi] = useState('')

  const sorgu = parametreler.toString()
  const { veri, hata, yukleniyor, yenile } = useVeri(
    useCallback(() => {
      const p = new URLSearchParams(sorgu)
      return api.menu({ ...Object.fromEntries(FILTRELER.map((f) => [f, p.get(f)])), sayfa: p.get('sayfa'), sayfaBoyutu: 8 })
    }, [sorgu]),
  )
  const kategori = parametreler.get('kategori') ?? ''
  const filtreli = FILTRELER.some((f) => parametreler.has(f))

  const satisiDegistir = async (urun) => {
    setIslemHatasi('')
    try {
      await api.satisDurumu(urun.id, !urun.satista)
      yenile()
    } catch (e) {
      setIslemHatasi(e.message)
    }
  }

  return (
    <>
      <header className="baslik">
        <h1>{yoneticiMi ? 'Menüyü yönet' : 'Tepsinizi şimdi doldurun, sıraya girmeden alın'}</h1>
        {yoneticiMi && <Link to="/menu/yeni" className="dugme">Ürün ekle</Link>}
      </header>

      <div className={yoneticiMi ? '' : 'menu-duzen'}>
        <div>
          <search>
            <form className="filtre" onSubmit={(e) => e.preventDefault()}>
              <fieldset className="kategoriler">
                <legend className="gizli">Kategori</legend>
                {[['', 'Hepsi'], ...Object.entries(KATEGORILER)].map(([kod, ad]) => (
                  <label key={kod}>
                    <input type="radio" name="kategori" checked={kategori === kod} onChange={() => degistir('kategori', kod)} />
                    <span>{ad}</span>
                  </label>
                ))}
              </fieldset>
              <Alan className="filtre__ara" etiket="Ara" placeholder="Örneğin köfte, yoğurtlu" {...arama} />
              <Alan as="select" etiket="Fiyat" value={parametreler.get('enCokFiyat') ?? ''} onChange={(e) => degistir('enCokFiyat', e.target.value)}>
                <option value="">Tümü</option>
                <option value="30">En çok 30 TL</option>
                <option value="50">En çok 50 TL</option>
                <option value="100">En çok 100 TL</option>
              </Alan>
              <Alan as="select" etiket="Sıralama" value={parametreler.get('sirala') ?? ''} onChange={(e) => degistir('sirala', e.target.value)}>
                <option value="">Öğün sırası</option>
                <option value="FiyatArtan">Önce ucuz</option>
                <option value="FiyatAzalan">Önce pahalı</option>
                <option value="KaloriArtan">Önce az kalorili</option>
              </Alan>
              <div className="filtre__alt">
                <label className="kutu">
                  <input type="checkbox" checked={parametreler.get('vejetaryen') === 'true'} onChange={(e) => degistir('vejetaryen', e.target.checked && 'true')} />
                  Vejetaryen
                </label>
                <label className="kutu">
                  <input type="checkbox" checked={parametreler.get('satista') === 'true'} onChange={(e) => degistir('satista', e.target.checked && 'true')} />
                  Yalnızca satıştakiler
                </label>
                <p role="status">{veri && `${veri.toplamKayit} ürün`}</p>
                {filtreli && <button type="button" className="metin-dugme" onClick={temizle}>Filtreleri temizle</button>}
              </div>
            </form>
          </search>

          <Bildirim>{hata?.message ?? islemHatasi}</Bildirim>
          {yukleniyor && !veri && <p>Menü yükleniyor…</p>}
          {veri?.toplamKayit === 0 && (
            <div className="bos panel">
              <h2>Bu aramaya uyan ürün yok</h2>
              <p>Daha kısa bir kelime deneyin ya da filtreleri temizleyin.</p>
            </div>
          )}
          {veri?.kayitlar.length > 0 && (
            <ul className="menu-liste" aria-busy={yukleniyor}>
              {veri.kayitlar.map((urun) => (
                <li key={urun.id} className={urun.satista ? '' : 'kapali'}>
                  <article>
                    <h2><Link to={`/menu/${urun.id}`}>{urun.ad}</Link></h2>
                    <p>{urun.aciklama}</p>
                    <p className="menu-liste__bilgi">
                      <span>{KATEGORILER[urun.kategori]}</span>
                      <span>{urun.kalori} kcal</span>
                      {urun.vejetaryen && <span className="vejetaryen">Vejetaryen</span>}
                    </p>
                  </article>
                  <strong className="fiyat">{tl(urun.fiyat)}</strong>
                  <div className="menu-liste__islem">
                    {yoneticiMi ? (
                      <>
                        <Link to={`/menu/${urun.id}/duzenle`} className="dugme dugme--acik">Düzenle<span className="gizli">: {urun.ad}</span></Link>
                        <button type="button" className="metin-dugme" onClick={() => satisiDegistir(urun)}>
                          {urun.satista ? 'Satıştan kaldır' : 'Satışa aç'}<span className="gizli">: {urun.ad}</span>
                        </button>
                      </>
                    ) : urun.satista ? (
                      <AdetSecici urun={urun} />
                    ) : (
                      <span>Satışta değil</span>
                    )}
                  </div>
                </li>
              ))}
            </ul>
          )}
          {veri && <Sayfalama sayfa={sayfa} toplamSayfa={veri.toplamSayfa} degistir={(n) => { degistir('sayfa', n > 1 ? String(n) : ''); window.scrollTo(0, 0) }} />}
        </div>

        {!yoneticiMi && (
          <aside className="tepsi-yani" aria-label="Tepsiniz">
            <Tabldot gozSec={(kod) => degistir('kategori', kod)} />
            <div className="tepsi-ozet">
              <p><strong>{tl(toplamTutar)}</strong> {toplamAdet > 0 ? `${toplamAdet} ürün` : 'Tepsi boş'}</p>
              {toplamAdet > 0 && <Link to="/siparis" className="dugme dugme--vurgu">Teslim saati seç</Link>}
            </div>
          </aside>
        )}
      </div>
    </>
  )
}
