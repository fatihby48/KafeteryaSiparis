import { useCallback, useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'

/**
 * Filtreleri adres çubuğunda tutar: yenileme, geri tuşu ve paylaşılan bağlantı aynı sonucu verir.
 * Filtre değişince ilk sayfaya dönülür.
 */
export function useFiltre() {
  const [parametreler, setParametreler] = useSearchParams()
  const degistir = useCallback(
    (ad, deger) =>
      setParametreler((onceki) => {
        const yeni = new URLSearchParams(onceki)
        if (deger) yeni.set(ad, deger)
        else yeni.delete(ad)
        if (ad !== 'sayfa') yeni.delete('sayfa')
        return yeni
      }, { replace: ad === 'ara' }),
    [setParametreler],
  )
  const temizle = useCallback(() => setParametreler({}), [setParametreler])
  return { parametreler, degistir, temizle, sayfa: Math.max(1, Number(parametreler.get('sayfa')) || 1) }
}

/** Arama kutusu: yazma durunca filtreye aktarır, filtre dışarıdan değişirse kutuyu günceller. */
export function useArama(parametreler, degistir) {
  const uygulanan = parametreler.get('ara') ?? ''
  const [metin, setMetin] = useState(uygulanan)

  useEffect(() => setMetin((m) => (m.trim() === uygulanan ? m : uygulanan)), [uygulanan])
  useEffect(() => {
    if (metin.trim() === uygulanan) return undefined
    const bekle = setTimeout(() => degistir('ara', metin.trim()), 300)
    return () => clearTimeout(bekle)
  }, [metin, uygulanan, degistir])

  return { value: metin, onChange: (e) => setMetin(e.target.value), type: 'search', maxLength: 50 }
}
