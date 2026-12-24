import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api/istemci'
import { useOturum } from '../baglam/oturum'
import Bildirim from '../bilesenler/Bildirim'
import DurumDugmeleri from '../bilesenler/DurumDugmeleri'
import { DURUMLAR, gun, saat, tl } from '../yardimci/bicim'
import { useVeri } from '../yardimci/kancalar'

const ASAMALAR = ['Alindi', 'Hazirlaniyor', 'Hazir', 'TeslimEdildi']
const YENILEME_MS = 20_000

export default function SiparisDetay() {
  const { id } = useParams()
  const { yoneticiMi } = useOturum()
  const { veri: siparis, hata, yenile } = useVeri(useCallback(() => api.siparis(id), [id]))
  const [islemHatasi, setIslemHatasi] = useState('')

  const suruyor = siparis && !['TeslimEdildi', 'IptalEdildi'].includes(siparis.durum)
  useEffect(() => {
    if (!suruyor) return undefined
    const zamanlayici = setInterval(yenile, YENILEME_MS)
    return () => clearInterval(zamanlayici)
  }, [suruyor, yenile])

  if (hata) {
    return (
      <section className="bos">
        <h1>Sipariş açılamadı</h1>
        <p>{hata.message}</p>
        <Link to="/siparisler" className="dugme">Siparişlere dön</Link>
      </section>
    )
  }
  if (!siparis) return <p>Yükleniyor…</p>

  const iptalEt = async () => {
    if (!window.confirm('Siparişiniz iptal edilsin mi?')) return
    try {
      await api.siparisIptal(siparis.id)
      setIslemHatasi('')
    } catch (e) {
      setIslemHatasi(e.message)
    }
    yenile()
  }
  const simdiki = ASAMALAR.indexOf(siparis.durum)

  return (
    <article className="panel orta">
      <p><Link to="/siparisler">Siparişlere dön</Link></p>
      <header className="fis">
        <div>
          <h1>{saat(siparis.teslimBaslangic)}-{saat(siparis.teslimBitis)}</h1>
          <p>{gun(siparis.teslimTarihi)}</p>
          {yoneticiMi && <p>{siparis.ogrenciAdSoyad}, {siparis.ogrenciNo}</p>}
        </div>
        <p className="fis__sira">Sıra no <strong>{siparis.siraNo}</strong></p>
      </header>

      {siparis.durum === 'IptalEdildi' ? (
        <Bildirim>Bu sipariş iptal edildi.</Bildirim>
      ) : (
        <ol className="asamalar" aria-label="Sipariş durumu">
          {ASAMALAR.map((a, i) => (
            <li key={a} className={i <= simdiki ? 'gecti' : ''} aria-current={i === simdiki ? 'step' : undefined}>{DURUMLAR[a]}</li>
          ))}
        </ol>
      )}
      <Bildirim>{islemHatasi}</Bildirim>

      <table>
        <caption className="gizli">Sipariş içeriği</caption>
        <thead><tr><th scope="col">Ürün</th><th scope="col">Adet</th><th scope="col">Tutar</th></tr></thead>
        <tbody>
          {siparis.kalemler.map((k) => (
            <tr key={k.menuUrunuId}><td>{k.urunAdi}</td><td>{k.adet}</td><td>{tl(k.tutar)}</td></tr>
          ))}
        </tbody>
        <tfoot><tr><th scope="row" colSpan={2}>{siparis.durum === 'IptalEdildi' ? 'Toplam' : 'Teslimde ödenecek'}</th><td><strong className="fiyat">{tl(siparis.toplamTutar)}</strong></td></tr></tfoot>
      </table>
      {siparis.not && <p><strong>Not:</strong> {siparis.not}</p>}

      {yoneticiMi && <DurumDugmeleri siparis={siparis} bitince={yenile} hataOlunca={setIslemHatasi} />}
      {!yoneticiMi && siparis.iptalEdilebilir && (
        <div className="dugmeler">
          <button type="button" className="dugme dugme--tehlike" onClick={iptalEt}>Siparişi iptal et</button>
          <p>Teslim saatine 30 dakika kalana kadar iptal edebilirsiniz.</p>
        </div>
      )}
    </article>
  )
}
