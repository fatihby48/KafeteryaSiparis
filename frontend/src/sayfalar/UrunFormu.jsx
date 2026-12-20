import { useCallback } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api/istemci'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import { KATEGORILER } from '../yardimci/bicim'
import { useForm, useVeri } from '../yardimci/kancalar'

const BOS = { ad: '', aciklama: '', kategori: '', fiyat: '', kalori: '', vejetaryen: false, alerjenler: '', satista: true }

function Form({ id, baslangic }) {
  const git = useNavigate()
  const form = useForm(baslangic, async (d) => {
    const govde = { ...d, fiyat: Number(d.fiyat), kalori: Number(d.kalori) }
    const kayit = id ? await api.urunGuncelle(id, govde) : await api.urunEkle(govde)
    git(`/menu/${id ?? kayit.id}`)
  })

  return (
    <form onSubmit={form.gonderildi} className="form form--ikili">
      <Bildirim>{form.hata?.message}</Bildirim>
      <Alan className="tam" etiket="Ürün adı" required minLength={2} maxLength={80} {...form.alan('ad')} />
      <Alan className="tam" as="textarea" rows={3} etiket="Açıklama" maxLength={400} {...form.alan('aciklama')} />
      <Alan as="select" etiket="Kategori" required {...form.alan('kategori')}>
        <option value="" disabled>Seçin</option>
        {Object.entries(KATEGORILER).map(([kod, ad]) => <option key={kod} value={kod}>{ad}</option>)}
      </Alan>
      <Alan etiket="Fiyat (TL)" type="number" required min={1} max={10000} step="0.01" {...form.alan('fiyat')} />
      <Alan etiket="Kalori (kcal)" type="number" required min={0} max={3000} step={1} {...form.alan('kalori')} />
      <Alan etiket="Alerjenler" maxLength={120} ipucu="Virgülle ayırın: Süt, gluten" {...form.alan('alerjenler')} />
      <label className="kutu"><input {...form.kutu('vejetaryen')} /> Vejetaryen</label>
      <label className="kutu"><input {...form.kutu('satista')} /> Satışta</label>
      <div className="dugmeler tam">
        <button className="dugme" disabled={form.gonderiliyor}>{id ? 'Değişiklikleri kaydet' : 'Ürünü ekle'}</button>
        <Link to={id ? `/menu/${id}` : '/'}>Vazgeç</Link>
      </div>
    </form>
  )
}

export default function UrunFormu() {
  const { id } = useParams()
  const { veri, hata } = useVeri(useCallback(() => (id ? api.urun(id) : Promise.resolve(BOS)), [id]))

  return (
    <section className="panel orta">
      <h1>{id ? 'Ürünü düzenle' : 'Yeni ürün'}</h1>
      <Bildirim>{hata?.message}</Bildirim>
      {veri && <Form key={id ?? 'yeni'} id={id} baslangic={{ ...veri, aciklama: veri.aciklama ?? '', alerjenler: veri.alerjenler ?? '' }} />}
    </section>
  )
}
