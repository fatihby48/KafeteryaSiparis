/** Tabldot tepsisindeki göz sırasıyla kategoriler. */
export const KATEGORILER = {
  Corba: 'Çorba',
  AnaYemek: 'Ana yemek',
  YanUrun: 'Yan ürün',
  Salata: 'Salata',
  Tatli: 'Tatlı',
  Icecek: 'İçecek',
}

export const DURUMLAR = {
  Alindi: 'Alındı',
  Hazirlaniyor: 'Hazırlanıyor',
  Hazir: 'Hazır',
  TeslimEdildi: 'Teslim edildi',
  IptalEdildi: 'İptal edildi',
}

const para = new Intl.NumberFormat('tr-TR', { minimumFractionDigits: 0, maximumFractionDigits: 2 })
export const tl = (tutar) => `${para.format(tutar)} TL`

/** "11:30:00" -> "11.30" */
export const saat = (deger) => deger.slice(0, 5).replace(':', '.')

const gunBicimi = new Intl.DateTimeFormat('tr-TR', { weekday: 'long', day: 'numeric', month: 'long', timeZone: 'UTC' })
/** "2026-12-28" -> "28 Aralık Pazartesi" */
export const gun = (tarih) => gunBicimi.format(new Date(`${tarih}T00:00:00Z`))

const isoGun = new Intl.DateTimeFormat('sv-SE', { timeZone: 'Europe/Istanbul' })
/** Kafeteryanın bulunduğu saat dilimine göre bugün, "2026-12-25" biçiminde. */
export const bugun = () => isoGun.format(new Date())

const gunEkle = (tarih, adet) => {
  const d = new Date(`${tarih}T00:00:00Z`)
  d.setUTCDate(d.getUTCDate() + adet)
  return d.toISOString().slice(0, 10)
}

/** Sipariş verilebilecek günler: bugünden yedi gün sonrasına kadar, hafta sonu hariç. */
export const siparisGunleri = () =>
  Array.from({ length: 8 }, (_, i) => gunEkle(bugun(), i)).filter(
    (t) => ![0, 6].includes(new Date(`${t}T00:00:00Z`).getUTCDay()),
  )
