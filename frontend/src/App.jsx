import { BrowserRouter, Route, Routes } from 'react-router-dom'
import OturumSaglayici from './baglam/OturumSaglayici'
import Yerlesim from './bilesenler/Yerlesim'
import Bulunamadi from './sayfalar/Bulunamadi'
import Giris from './sayfalar/Giris'
import Kayit from './sayfalar/Kayit'

export default function App() {
  return (
    <OturumSaglayici>
      <BrowserRouter>
        <Routes>
          <Route element={<Yerlesim />}>
            <Route path="giris" element={<Giris />} />
            <Route path="kayit" element={<Kayit />} />
            <Route path="*" element={<Bulunamadi />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </OturumSaglayici>
  )
}
