import { EN_COK_ADET, useTepsi } from '../baglam/tepsi'

/** Üründen tepside yoksa ekleme düğmesi, varsa adet ayarı. */
export default function AdetSecici({ urun }) {
  const { adet, adetDegistir } = useTepsi()
  const sayi = adet(urun.id)

  if (sayi === 0) {
    return (
      <button type="button" className="dugme" onClick={() => adetDegistir(urun, 1)}>
        Tepsiye koy<span className="gizli">: {urun.ad}</span>
      </button>
    )
  }
  return (
    <div className="adet" role="group" aria-label={`${urun.ad} adedi`}>
      <button type="button" aria-label="Bir azalt" onClick={() => adetDegistir(urun, -1)}>−</button>
      <output aria-live="polite">{sayi}</output>
      <button type="button" aria-label="Bir artır" disabled={sayi >= EN_COK_ADET} onClick={() => adetDegistir(urun, 1)}>+</button>
    </div>
  )
}
