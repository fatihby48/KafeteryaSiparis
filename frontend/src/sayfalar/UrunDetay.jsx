import { useCallback, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/istemci'
import { useOturum } from '../baglam/oturum'
import AdetSecici from '../bilesenler/AdetSecici'
import Bildirim from '../bilesenler/Bildirim'
import { KATEGORILER, tl } from '../yardimci/bicim'
import { useVeri } from '../yardimci/kancalar'

export default function UrunDetay() {
  const { id } = useParams()
  const { yoneticiMi } = useOturum()
  const git = useNavigate()
  const { veri: urun, hata } = useVeri(useCallback(() => api.urun(id), [id]))
  const [silHatasi, setSilHatasi] = useState('')

  if (hata) {
    return (
      <section className="bos">
        <h1>{hata.durum === 404 ? 'Ürün menüde yok' : 'Ürün açılamadı'}</h1>
        <p>{hata.message}</p>
        <Link to="/" className="dugme">Menüye dön</Link>
      </section>
    )
  }
  if (!urun) return <p>Yükleniyor…</p>

  const sil = async () => {
    if (!window.confirm(`${urun.ad} menüden kalıcı olarak silinsin mi?`)) return
    try {
      await api.urunSil(urun.id)
      git('/')
    } catch (e) {
      setSilHatasi(e.message)
    }
  }

  return (
    <article className="panel orta">
      <p><Link to={`/?kategori=${urun.kategori}`}>{KATEGORILER[urun.kategori]} seçeneklerine dön</Link></p>
      <header className="baslik">
        <h1>{urun.ad}</h1>
        <strong className="fiyat fiyat--buyuk">{tl(urun.fiyat)}</strong>
      </header>
      {urun.aciklama && <p>{urun.aciklama}</p>}
      <dl className="kunye">
        <div><dt>Kalori</dt><dd>{urun.kalori} kcal</dd></div>
        <div><dt>Beslenme</dt><dd>{urun.vejetaryen ? 'Vejetaryen' : 'Et, tavuk veya balık içerir'}</dd></div>
        <div><dt>Alerjenler</dt><dd>{urun.alerjenler ?? 'Bildirilen alerjen yok'}</dd></div>
      </dl>
      <Bildirim>{silHatasi}</Bildirim>
      <div className="dugmeler">
        {yoneticiMi ? (
          <>
            <Link to={`/menu/${urun.id}/duzenle`} className="dugme">Düzenle</Link>
            <button type="button" className="dugme dugme--tehlike" onClick={sil}>Sil</button>
          </>
        ) : urun.satista ? (
          <>
            <AdetSecici urun={urun} />
            <Link to="/siparis">Tepsiye git</Link>
          </>
        ) : (
          <p>Bu ürün şu anda satışta değil.</p>
        )}
      </div>
    </article>
  )
}
