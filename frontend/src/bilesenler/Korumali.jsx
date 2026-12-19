import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useOturum } from '../baglam/oturum'

/** Giriş isteyen sayfalar. rol verilirse yalnızca o rol görebilir; asıl denetim API'dedir. */
export default function Korumali({ rol }) {
  const { kullanici } = useOturum()
  const { pathname } = useLocation()

  if (!kullanici) return <Navigate to="/giris" replace state={{ donus: pathname }} />
  if (rol && kullanici.rol !== rol) {
    return (
      <section className="bos">
        <h1>Bu sayfa size kapalı</h1>
        <p>{rol === 'Yonetici' ? 'Yalnızca kafeterya yöneticileri görebilir.' : 'Yalnızca öğrenci hesapları kullanabilir.'}</p>
      </section>
    )
  }
  return <Outlet />
}
