import { useEffect, useState } from 'react'
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useOturum } from '../baglam/oturum'

function baglantilar({ yoneticiMi, ogrenciMi }) {
  const liste = [['/', 'Menü']]
  if (ogrenciMi) liste.push(['/siparisler', 'Siparişlerim'], ['/profil', 'Profil'])
  if (yoneticiMi) {
    liste.push(['/siparisler', 'Siparişler'], ['/teslim-saatleri', 'Teslim saatleri'], ['/ogrenciler', 'Öğrenciler'])
  }
  return liste
}

export default function Yerlesim() {
  const oturum = useOturum()
  const [acik, setAcik] = useState(false)
  const { pathname } = useLocation()
  const git = useNavigate()

  useEffect(() => {
    setAcik(false)
    window.scrollTo(0, 0)
  }, [pathname])

  const cikis = () => {
    oturum.cikisYap()
    git('/')
  }

  return (
    <>
      <a className="atla" href="#icerik">İçeriğe geç</a>
      <header className="ust">
        <div className="kap ust__ic">
          <Link to="/" className="marka">
            <svg viewBox="0 0 34 26" aria-hidden="true">
              <rect x="0" y="0" width="13" height="11" rx="3" className="marka__dolu" />
              <rect x="16" y="0" width="18" height="11" rx="3" />
              <rect x="0" y="14" width="34" height="12" rx="3" />
            </svg>
            Tepsi
          </Link>
          <button type="button" className="menu-dugme" aria-expanded={acik} aria-controls="gezinme" onClick={() => setAcik(!acik)}>
            {acik ? 'Kapat' : 'Gezin'}
          </button>
          <nav id="gezinme" className={acik ? 'gezinme gezinme--acik' : 'gezinme'} aria-label="Ana gezinme">
            <ul>
              {baglantilar(oturum).map(([yol, ad]) => (
                <li key={yol}><NavLink to={yol} end={yol === '/'}>{ad}</NavLink></li>
              ))}
            </ul>
            {oturum.kullanici ? (
              <div className="gezinme__hesap">
                <span>{oturum.kullanici.adSoyad}</span>
                <button type="button" className="dugme dugme--acik" onClick={cikis}>Çıkış yap</button>
              </div>
            ) : (
              <div className="gezinme__hesap">
                <Link to="/giris">Giriş yap</Link>
                <Link to="/kayit" className="dugme dugme--vurgu">Kayıt ol</Link>
              </div>
            )}
          </nav>
        </div>
      </header>
      <main id="icerik" className="kap icerik" tabIndex={-1}>
        <Outlet />
      </main>
      <footer className="alt">
        <div className="kap">
          <p>Siparişler hafta içi, seçtiğiniz saatte kafeterya bankosundan teslim edilir. Web Programlama dersi projesi.</p>
        </div>
      </footer>
    </>
  )
}
