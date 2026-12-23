import { useCallback, useState } from 'react'
import { api } from '../api/istemci'
import { useOturum } from '../baglam/oturum'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import { useForm, useVeri } from '../yardimci/kancalar'

function ProfilFormu({ ogrenci }) {
  const { adiGuncelle } = useOturum()
  const [kaydedildi, setKaydedildi] = useState(false)
  const form = useForm({ ad: ogrenci.ad, soyad: ogrenci.soyad, bolum: ogrenci.bolum }, async (d) => {
    setKaydedildi(false)
    await api.ogrenciGuncelle(ogrenci.id, d)
    adiGuncelle(`${d.ad.trim()} ${d.soyad.trim()}`)
    setKaydedildi(true)
  })
  return (
    <form className="form" onSubmit={form.gonderildi}>
      <Bildirim>{form.hata?.message}</Bildirim>
      {kaydedildi && <Bildirim tur="basari">Değişiklikler kaydedildi.</Bildirim>}
      <Alan etiket="Ad" required minLength={2} maxLength={50} {...form.alan('ad')} />
      <Alan etiket="Soyad" required minLength={2} maxLength={50} {...form.alan('soyad')} />
      <Alan etiket="Bölüm" required minLength={2} maxLength={100} {...form.alan('bolum')} />
      <button className="dugme" disabled={form.gonderiliyor}>Değişiklikleri kaydet</button>
    </form>
  )
}

export default function Profil() {
  const { kullanici } = useOturum()
  const id = kullanici.ogrenciId
  const { veri: ogrenci, hata } = useVeri(useCallback(() => api.ogrenci(id), [id]))

  return (
    <section className="dar panel">
      <h1>Profil</h1>
      <Bildirim>{hata?.message}</Bildirim>
      {ogrenci && (
        <>
          <dl className="kunye">
            <div><dt>Öğrenci numarası</dt><dd>{ogrenci.ogrenciNo}</dd></div>
            <div><dt>E-posta</dt><dd>{ogrenci.eposta}</dd></div>
          </dl>
          <ProfilFormu ogrenci={ogrenci} />
        </>
      )}
    </section>
  )
}
