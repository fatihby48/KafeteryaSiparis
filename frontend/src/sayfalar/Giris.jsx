import { Link, Navigate, useLocation } from 'react-router-dom'
import Alan from '../bilesenler/Alan'
import Bildirim from '../bilesenler/Bildirim'
import { useOturum } from '../baglam/oturum'
import { useForm } from '../yardimci/kancalar'

export default function Giris() {
  const { kullanici, girisYap } = useOturum()
  const { state } = useLocation()
  const form = useForm({ eposta: '', sifre: '' }, girisYap)

  if (kullanici) return <Navigate to={state?.donus ?? '/'} replace />

  return (
    <section className="dar panel">
      <h1>Giriş yap</h1>
      {state?.donus === '/siparis' && <p>Siparişi tamamlamak için giriş yapın. Tepsiniz sizi bekliyor.</p>}
      <form onSubmit={form.gonderildi} className="form">
        <Bildirim>{form.hata?.message}</Bildirim>
        <Alan etiket="E-posta" type="email" autoComplete="email" required maxLength={120} {...form.alan('eposta')} />
        <Alan etiket="Şifre" type="password" autoComplete="current-password" required maxLength={64} {...form.alan('sifre')} />
        <button className="dugme" disabled={form.gonderiliyor}>Giriş yap</button>
      </form>
      <p>Hesabınız yok mu? <Link to="/kayit" state={state}>Kayıt olun</Link></p>
    </section>
  )
}
