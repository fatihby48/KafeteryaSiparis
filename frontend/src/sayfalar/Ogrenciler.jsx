import { useCallback } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/istemci'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import Sayfalama from '../bilesenler/Sayfalama'
import { useVeri } from '../yardimci/kancalar'
import { useArama, useFiltre } from '../yardimci/useFiltre'

export default function Ogrenciler() {
  const { parametreler, degistir, sayfa } = useFiltre()
  const arama = useArama(parametreler, degistir)
  const ara = parametreler.get('ara')
  const { veri, hata } = useVeri(useCallback(() => api.ogrenciler({ ara, sayfa, sayfaBoyutu: 15 }), [ara, sayfa]))

  return (
    <>
      <header className="baslik"><h1>Öğrenciler</h1></header>
      <section className="panel" aria-label="Öğrenci listesi">
        <search><Alan etiket="Ara" placeholder="Ad, soyad veya numara" {...arama} /></search>
        <Bildirim>{hata?.message}</Bildirim>
        {veri?.toplamKayit === 0 && <p>{ara ? 'Bu aramaya uyan öğrenci yok.' : 'Henüz kayıtlı öğrenci yok.'}</p>}
        {veri?.toplamKayit > 0 && (
          <table className="yigilan">
            <thead><tr><th scope="col">Öğrenci</th><th scope="col">Numara</th><th scope="col">Bölüm</th><th scope="col">E-posta</th><th scope="col">Sipariş</th></tr></thead>
            <tbody>
              {veri.kayitlar.map((o) => (
                <tr key={o.id}>
                  <td data-baslik="Öğrenci"><strong>{o.ad} {o.soyad}</strong></td>
                  <td data-baslik="Numara">{o.ogrenciNo}</td>
                  <td data-baslik="Bölüm">{o.bolum}</td>
                  <td data-baslik="E-posta">{o.eposta}</td>
                  <td data-baslik="Sipariş">
                    {o.siparisSayisi > 0 ? <Link to={`/siparisler?ara=${o.ogrenciNo}`}>{o.siparisSayisi} sipariş</Link> : 'Yok'}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
      {veri && <Sayfalama sayfa={sayfa} toplamSayfa={veri.toplamSayfa} degistir={(n) => degistir('sayfa', n > 1 ? String(n) : '')} />}
    </>
  )
}
