import { useState } from 'react'
import { api } from '../api/istemci'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import { saat } from '../yardimci/bicim'
import { useForm, useVeri } from '../yardimci/kancalar'

const BOS = { baslangic: '', bitis: '', kapasite: '20', aktif: true }

function SaatFormu({ duzenlenen, bitti, vazgec }) {
  const form = useForm(
    duzenlenen
      ? { ...duzenlenen, baslangic: duzenlenen.baslangic.slice(0, 5), bitis: duzenlenen.bitis.slice(0, 5) }
      : BOS,
    async (d) => {
      const govde = { baslangic: d.baslangic, bitis: d.bitis, kapasite: Number(d.kapasite), aktif: d.aktif }
      if (duzenlenen) await api.saatGuncelle(duzenlenen.id, govde)
      else await api.saatEkle(govde)
      form.setDegerler(BOS)
      bitti(duzenlenen ? 'Teslim saati kaydedildi.' : 'Teslim saati eklendi.')
    },
  )
  return (
    <form className="panel form" onSubmit={form.gonderildi}>
      <h2>{duzenlenen ? `${saat(duzenlenen.baslangic)} saatini düzenle` : 'Yeni teslim saati'}</h2>
      <Bildirim>{form.hata?.message}</Bildirim>
      <Alan etiket="Başlangıç" type="time" required {...form.alan('baslangic')} />
      <Alan etiket="Bitiş" type="time" required {...form.alan('bitis')} />
      <Alan etiket="Günlük kapasite" type="number" required min={1} max={500} ipucu="Bu aralıkta bir günde alınacak en çok sipariş." {...form.alan('kapasite')} />
      <label className="kutu"><input {...form.kutu('aktif')} /> Siparişe açık</label>
      <div className="dugmeler">
        <button className="dugme" disabled={form.gonderiliyor}>{duzenlenen ? 'Kaydet' : 'Ekle'}</button>
        {duzenlenen && <button type="button" className="metin-dugme" onClick={vazgec}>Vazgeç</button>}
      </div>
    </form>
  )
}

export default function TeslimSaatleri() {
  const { veri: saatler, hata, yenile } = useVeri(api.saatler)
  const [duzenlenen, setDuzenlenen] = useState(null)
  const [bildirim, setBildirim] = useState(null)

  const bitti = (metin) => {
    setBildirim({ tur: 'basari', metin })
    setDuzenlenen(null)
    yenile()
  }
  const sil = async (s) => {
    if (!window.confirm(`${saat(s.baslangic)}-${saat(s.bitis)} aralığı silinsin mi?`)) return
    try {
      await api.saatSil(s.id)
      bitti('Teslim saati silindi.')
    } catch (e) {
      setBildirim({ tur: 'hata', metin: e.message })
    }
  }

  return (
    <>
      <header className="baslik"><h1>Teslim saatleri</h1></header>
      <div className="menu-duzen">
        <section className="panel" aria-label="Tanımlı saatler">
          <Bildirim tur={bildirim?.tur}>{bildirim?.metin ?? hata?.message}</Bildirim>
          {saatler?.length === 0 && <p>Tanımlı teslim saati yok. Formdan ilkini ekleyin.</p>}
          {saatler?.length > 0 && (
            <table className="yigilan">
              <thead><tr><th scope="col">Aralık</th><th scope="col">Kapasite</th><th scope="col">Durum</th><th scope="col">İşlem</th></tr></thead>
              <tbody>
                {saatler.map((s) => (
                  <tr key={s.id}>
                    <td data-baslik="Aralık"><strong>{saat(s.baslangic)}-{saat(s.bitis)}</strong></td>
                    <td data-baslik="Kapasite">{s.kapasite} sipariş</td>
                    <td data-baslik="Durum">{s.aktif ? 'Açık' : 'Kapalı'}</td>
                    <td>
                      <div className="dugmeler">
                        <button type="button" className="metin-dugme" onClick={() => setDuzenlenen(s)}>Düzenle<span className="gizli">: {saat(s.baslangic)}</span></button>
                        <button type="button" className="metin-dugme" onClick={() => sil(s)}>Sil<span className="gizli">: {saat(s.baslangic)}</span></button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </section>
        <SaatFormu key={duzenlenen?.id ?? 'yeni'} duzenlenen={duzenlenen} bitti={bitti} vazgec={() => setDuzenlenen(null)} />
      </div>
    </>
  )
}
