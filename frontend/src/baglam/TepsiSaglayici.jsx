import { useCallback, useEffect, useMemo, useState } from 'react'
import { EN_COK_ADET, EN_COK_URUN, TepsiBaglami } from './tepsi'

const ANAHTAR = 'tepsi_icerik'

function oku() {
  try {
    const icerik = JSON.parse(localStorage.getItem(ANAHTAR))
    return Array.isArray(icerik) ? icerik : []
  } catch {
    return []
  }
}

/** Henüz verilmemiş sipariş. Fiyatlar yalnızca gösterim içindir; tutarı sunucu hesaplar. */
export default function TepsiSaglayici({ children }) {
  const [kalemler, setKalemler] = useState(oku)

  useEffect(() => localStorage.setItem(ANAHTAR, JSON.stringify(kalemler)), [kalemler])

  const adetDegistir = useCallback((urun, fark) => {
    setKalemler((onceki) => {
      const mevcut = onceki.find((k) => k.id === urun.id)
      if (!mevcut) {
        if (fark < 1 || onceki.length >= EN_COK_URUN) return onceki
        const { id, ad, fiyat, kategori } = urun
        return [...onceki, { id, ad, fiyat, kategori, adet: 1 }]
      }
      const adet = Math.min(EN_COK_ADET, mevcut.adet + fark)
      return adet < 1 ? onceki.filter((k) => k.id !== urun.id) : onceki.map((k) => (k.id === urun.id ? { ...k, adet } : k))
    })
  }, [])

  /** Güncel fiyatları işler; menüden kalkan veya satışa kapanan ürünleri (null) çıkarır. */
  const tazele = useCallback((guncelUrunler) => {
    setKalemler((onceki) =>
      onceki.flatMap((k) => {
        if (!guncelUrunler.has(k.id)) return [k]
        const u = guncelUrunler.get(k.id)
        return u ? [{ ...k, ad: u.ad, fiyat: u.fiyat, kategori: u.kategori }] : []
      }),
    )
  }, [])

  const deger = useMemo(
    () => ({
      kalemler,
      adetDegistir,
      tazele,
      bosalt: () => setKalemler([]),
      adet: (id) => kalemler.find((k) => k.id === id)?.adet ?? 0,
      toplamAdet: kalemler.reduce((t, k) => t + k.adet, 0),
      toplamTutar: kalemler.reduce((t, k) => t + k.adet * k.fiyat, 0),
    }),
    [kalemler, adetDegistir, tazele],
  )
  return <TepsiBaglami.Provider value={deger}>{children}</TepsiBaglami.Provider>
}
