import { BrowserRouter, Route, Routes } from 'react-router-dom'
import OturumSaglayici from './baglam/OturumSaglayici'
import TepsiSaglayici from './baglam/TepsiSaglayici'
import Korumali from './bilesenler/Korumali'
import Yerlesim from './bilesenler/Yerlesim'
import Bulunamadi from './sayfalar/Bulunamadi'
import Giris from './sayfalar/Giris'
import Kayit from './sayfalar/Kayit'
import Menu from './sayfalar/Menu'
import Ogrenciler from './sayfalar/Ogrenciler'
import Profil from './sayfalar/Profil'
import SiparisDetay from './sayfalar/SiparisDetay'
import SiparisVer from './sayfalar/SiparisVer'
import Siparisler from './sayfalar/Siparisler'
import TeslimSaatleri from './sayfalar/TeslimSaatleri'
import UrunDetay from './sayfalar/UrunDetay'
import UrunFormu from './sayfalar/UrunFormu'

export default function App() {
  return (
    <OturumSaglayici>
      <TepsiSaglayici>
        <BrowserRouter>
          <Routes>
            <Route element={<Yerlesim />}>
              <Route index element={<Menu />} />
              <Route path="menu/:id" element={<UrunDetay />} />
              <Route path="giris" element={<Giris />} />
              <Route path="kayit" element={<Kayit />} />
              <Route element={<Korumali />}>
                <Route path="siparisler" element={<Siparisler />} />
                <Route path="siparisler/:id" element={<SiparisDetay />} />
              </Route>
              <Route element={<Korumali rol="Ogrenci" />}>
                <Route path="siparis" element={<SiparisVer />} />
                <Route path="profil" element={<Profil />} />
              </Route>
              <Route element={<Korumali rol="Yonetici" />}>
                <Route path="teslim-saatleri" element={<TeslimSaatleri />} />
                <Route path="ogrenciler" element={<Ogrenciler />} />
                <Route path="menu/yeni" element={<UrunFormu />} />
                <Route path="menu/:id/duzenle" element={<UrunFormu />} />
              </Route>
              <Route path="*" element={<Bulunamadi />} />
            </Route>
          </Routes>
        </BrowserRouter>
      </TepsiSaglayici>
    </OturumSaglayici>
  )
}
