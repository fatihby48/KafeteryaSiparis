import { useTepsi } from '../baglam/tepsi'
import { KATEGORILER } from '../yardimci/bicim'
import AdetSecici from './AdetSecici'

/**
 * Tabldot tepsisi: her kategori tepsinin bir gözüdür, seçilen ürünler kendi gözüne yerleşir.
 * gozSec verilirse boş göz, o kategorinin menüsünü açan bir düğme olur.
 */
export default function Tabldot({ gozSec }) {
  const { kalemler } = useTepsi()
  return (
    <ul className="tabldot">
      {Object.entries(KATEGORILER).map(([kod, ad]) => {
        const icindekiler = kalemler.filter((k) => k.kategori === kod)
        return (
          <li key={kod} className={`goz goz--${kod} ${icindekiler.length ? 'goz--dolu' : ''}`}>
            {icindekiler.length === 0 &&
              (gozSec ? (
                <button type="button" className="goz__bos" onClick={() => gozSec(kod)}>
                  {ad}<span className="gizli"> gözü boş, seçenekleri göster</span>
                </button>
              ) : (
                <span className="goz__bos">{ad}</span>
              ))}
            {icindekiler.map((k) => (
              <div key={k.id} className="goz__urun">
                <span>{k.ad}</span>
                <AdetSecici urun={k} />
              </div>
            ))}
          </li>
        )
      })}
    </ul>
  )
}
