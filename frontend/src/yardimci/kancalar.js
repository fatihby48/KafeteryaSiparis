import { useCallback, useEffect, useState } from 'react'

/**
 * Veri çeker; bağımlılık değişince yeniden çeker ve geç gelen eski yanıtları yok sayar.
 * getir işlevi useCallback ile sabitlenmiş olmalıdır.
 */
export function useVeri(getir) {
  const [durum, setDurum] = useState({ veri: null, hata: null, yukleniyor: true })
  const [surum, setSurum] = useState(0)

  useEffect(() => {
    let gecerli = true
    setDurum((d) => ({ ...d, hata: null, yukleniyor: true }))
    getir().then(
      (veri) => gecerli && setDurum({ veri, hata: null, yukleniyor: false }),
      (hata) => gecerli && setDurum({ veri: null, hata, yukleniyor: false }),
    )
    return () => {
      gecerli = false
    }
  }, [getir, surum])

  return { ...durum, yenile: useCallback(() => setSurum((s) => s + 1), []) }
}

/** Form değerleri, sunucudan dönen alan hataları ve gönderme durumu. */
export function useForm(baslangic, gonder) {
  const [degerler, setDegerler] = useState(baslangic)
  const [hata, setHata] = useState(null)
  const [gonderiliyor, setGonderiliyor] = useState(false)

  const alan = (ad) => ({
    name: ad,
    value: degerler[ad],
    hata: hata?.alanlar?.[ad],
    onChange: (e) => setDegerler((d) => ({ ...d, [ad]: e.target.value })),
  })
  const kutu = (ad) => ({
    type: 'checkbox',
    name: ad,
    checked: degerler[ad],
    onChange: (e) => setDegerler((d) => ({ ...d, [ad]: e.target.checked })),
  })
  const gonderildi = async (e) => {
    e.preventDefault()
    setGonderiliyor(true)
    setHata(null)
    try {
      await gonder(degerler)
    } catch (err) {
      setHata(err)
    } finally {
      setGonderiliyor(false)
    }
  }
  return { degerler, setDegerler, alan, kutu, hata, gonderiliyor, gonderildi }
}
