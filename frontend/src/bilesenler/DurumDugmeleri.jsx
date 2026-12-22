import { api } from '../api/istemci'

const SONRAKI = {
  Alindi: ['Hazirlaniyor', 'Hazırlamaya başla'],
  Hazirlaniyor: ['Hazir', 'Hazır olarak işaretle'],
  Hazir: ['TeslimEdildi', 'Teslim et'],
}

/** Yöneticinin siparişi bir sonraki aşamaya geçirmesi veya iptal etmesi. */
export default function DurumDugmeleri({ siparis, bitince, hataOlunca }) {
  const sonraki = SONRAKI[siparis.durum]
  if (!sonraki) return null

  const gecir = async (durum) => {
    if (durum === 'IptalEdildi' && !window.confirm(`${siparis.ogrenciAdSoyad} adlı öğrencinin siparişi iptal edilsin mi?`)) return
    try {
      await api.siparisDurumu(siparis.id, durum)
      hataOlunca('')
    } catch (e) {
      hataOlunca(e.message)
    }
    bitince()
  }
  return (
    <div className="dugmeler">
      <button type="button" className="dugme" onClick={() => gecir(sonraki[0])}>{sonraki[1]}</button>
      <button type="button" className="dugme dugme--tehlike" onClick={() => gecir('IptalEdildi')}>İptal et</button>
    </div>
  )
}
