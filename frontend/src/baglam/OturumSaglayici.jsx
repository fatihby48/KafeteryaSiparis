import { useCallback, useEffect, useMemo, useState } from 'react'
import { api, oturumDeposu, oturumDusunceDinle } from '../api/istemci'
import { OturumBaglami } from './oturum'

export default function OturumSaglayici({ children }) {
  const [oturum, setOturum] = useState(oturumDeposu.oku)

  const degistir = useCallback((yeni) => {
    oturumDeposu.yaz(yeni)
    setOturum(yeni)
    return yeni?.kullanici
  }, [])

  useEffect(() => oturumDusunceDinle(() => degistir(null)), [degistir])

  const deger = useMemo(() => {
    const kullanici = oturum?.kullanici ?? null
    return {
      kullanici,
      yoneticiMi: kullanici?.rol === 'Yonetici',
      ogrenciMi: kullanici?.rol === 'Ogrenci',
      girisYap: async (bilgi) => degistir(await api.giris(bilgi)),
      kayitOl: async (bilgi) => degistir(await api.kayit(bilgi)),
      cikisYap: () => degistir(null),
      adiGuncelle: (adSoyad) => degistir({ ...oturum, kullanici: { ...kullanici, adSoyad } }),
    }
  }, [oturum, degistir])

  return <OturumBaglami.Provider value={deger}>{children}</OturumBaglami.Provider>
}
