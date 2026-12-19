import { Link, Navigate, useLocation } from 'react-router-dom'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import { useOturum } from '../baglam/oturum'
import { useForm } from '../yardimci/kancalar'

const BOS = { ogrenciNo: '', ad: '', soyad: '', bolum: '', eposta: '', sifre: '' }

export default function Kayit() {
  const { kullanici, kayitOl } = useOturum()
  const { state } = useLocation()
  const form = useForm(BOS, kayitOl)

  if (kullanici) return <Navigate to={state?.donus ?? '/'} replace />

  return (
    <section className="dar panel">
      <h1>Öğrenci hesabı aç</h1>
      <form onSubmit={form.gonderildi} className="form form--ikili">
        <Bildirim>{form.hata?.message}</Bildirim>
        <Alan etiket="Ad" autoComplete="given-name" required minLength={2} maxLength={50} {...form.alan('ad')} />
        <Alan etiket="Soyad" autoComplete="family-name" required minLength={2} maxLength={50} {...form.alan('soyad')} />
        <Alan etiket="Öğrenci numarası" inputMode="numeric" required pattern="\d{6,12}" title="6-12 rakam" {...form.alan('ogrenciNo')} />
        <Alan etiket="Bölüm" required minLength={2} maxLength={100} {...form.alan('bolum')} />
        <Alan className="tam" etiket="E-posta" type="email" autoComplete="email" required maxLength={120} {...form.alan('eposta')} />
        <Alan className="tam" etiket="Şifre" type="password" autoComplete="new-password" required minLength={8} maxLength={64}
          ipucu="En az 8 karakter; bir harf ve bir rakam içermeli." {...form.alan('sifre')} />
        <button className="dugme tam" disabled={form.gonderiliyor}>Kayıt ol</button>
      </form>
      <p>Hesabınız var mı? <Link to="/giris" state={state}>Giriş yapın</Link></p>
    </section>
  )
}
