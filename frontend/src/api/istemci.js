// REST API ile konuşan tek nokta. Oturum varsa JWT her isteğe eklenir.
const ANAHTAR = 'tepsi_oturum'

export class ApiHatasi extends Error {
  constructor(durum, mesaj, alanlar = {}) {
    super(mesaj)
    this.durum = durum
    this.alanlar = alanlar
  }
}

export const oturumDeposu = {
  oku() {
    try {
      const oturum = JSON.parse(localStorage.getItem(ANAHTAR))
      return oturum && new Date(oturum.gecerlilikSonu) > new Date() ? oturum : null
    } catch {
      return null
    }
  },
  yaz(oturum) {
    if (oturum) localStorage.setItem(ANAHTAR, JSON.stringify(oturum))
    else localStorage.removeItem(ANAHTAR)
  },
}

let oturumDusunce = () => {}
/** Sunucu geçerli sanılan bir oturumu 401 ile reddederse çağrılacak işlev. */
export const oturumDusunceDinle = (fn) => {
  oturumDusunce = fn
}

const VARSAYILAN_ILETILER = {
  400: 'Gönderilen bilgiler geçersiz.',
  401: 'Bu işlem için giriş yapın.',
  403: 'Bu işlem için yetkiniz yok.',
  404: 'Aradığınız kayıt bulunamadı.',
}

function sorguEkle(yol, sorgu = {}) {
  const dolu = Object.entries(sorgu).filter(([, d]) => d !== undefined && d !== null && d !== '')
  return dolu.length ? `${yol}?${new URLSearchParams(dolu)}` : yol
}

async function istek(method, yol, { govde, sorgu } = {}) {
  const oturum = oturumDeposu.oku()
  const headers = { Accept: 'application/json' }
  if (govde) headers['Content-Type'] = 'application/json'
  if (oturum) headers.Authorization = `Bearer ${oturum.token}`

  let yanit
  try {
    yanit = await fetch(sorguEkle(`/api${yol}`, sorgu), { method, headers, body: govde && JSON.stringify(govde) })
  } catch {
    throw new ApiHatasi(0, 'Sunucuya ulaşılamadı. Bağlantınızı kontrol edip yeniden deneyin.')
  }

  if (yanit.status === 204) return null
  const veri = await yanit.json().catch(() => null)
  if (yanit.ok) return veri

  if (yanit.status === 401 && oturum) oturumDusunce()

  // ValidationProblemDetails: { errors: { OgrenciNo: ["..."] } } -> { ogrenciNo: "..." }
  const alanlar = Object.fromEntries(
    Object.entries(veri?.errors ?? {}).map(([ad, iletiler]) => [ad[0]?.toLowerCase() + ad.slice(1), iletiler[0]]),
  )
  const ilkAlan = Object.values(alanlar)[0]
  throw new ApiHatasi(
    yanit.status,
    veri?.detail ?? ilkAlan ?? VARSAYILAN_ILETILER[yanit.status] ?? 'Sunucuda beklenmeyen bir hata oluştu.',
    alanlar,
  )
}

export const api = {
  giris: (govde) => istek('POST', '/auth/giris', { govde }),
  kayit: (govde) => istek('POST', '/auth/kayit', { govde }),

  menu: (sorgu) => istek('GET', '/menu', { sorgu }),
  urun: (id) => istek('GET', `/menu/${id}`),
  urunEkle: (govde) => istek('POST', '/menu', { govde }),
  urunGuncelle: (id, govde) => istek('PUT', `/menu/${id}`, { govde }),
  satisDurumu: (id, satista) => istek('PATCH', `/menu/${id}/satis`, { govde: { satista } }),
  urunSil: (id) => istek('DELETE', `/menu/${id}`),

  saatler: () => istek('GET', '/teslim-saatleri'),
  uygunluk: (tarih) => istek('GET', `/teslim-saatleri/uygunluk/${tarih}`),
  saatEkle: (govde) => istek('POST', '/teslim-saatleri', { govde }),
  saatGuncelle: (id, govde) => istek('PUT', `/teslim-saatleri/${id}`, { govde }),
  saatSil: (id) => istek('DELETE', `/teslim-saatleri/${id}`),

  siparisler: (sorgu) => istek('GET', '/siparisler', { sorgu }),
  siparis: (id) => istek('GET', `/siparisler/${id}`),
  siparisVer: (govde) => istek('POST', '/siparisler', { govde }),
  siparisDurumu: (id, durum) => istek('PATCH', `/siparisler/${id}/durum`, { govde: { durum } }),
  siparisIptal: (id) => istek('PATCH', `/siparisler/${id}/iptal`),

  ogrenciler: (sorgu) => istek('GET', '/ogrenciler', { sorgu }),
  ogrenci: (id) => istek('GET', `/ogrenciler/${id}`),
  ogrenciGuncelle: (id, govde) => istek('PUT', `/ogrenciler/${id}`, { govde }),
}
