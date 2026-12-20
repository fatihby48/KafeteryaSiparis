/** Önceki/sonraki ve sayfa numaraları; uzun listede aradaki sayfaları kısaltır. */
export default function Sayfalama({ sayfa, toplamSayfa, degistir }) {
  if (toplamSayfa <= 1) return null
  const gorunen = Array.from({ length: toplamSayfa }, (_, i) => i + 1).filter(
    (n) => n === 1 || n === toplamSayfa || Math.abs(n - sayfa) <= 1,
  )
  return (
    <nav className="sayfalama" aria-label="Sayfalar">
      <button type="button" disabled={sayfa <= 1} onClick={() => degistir(sayfa - 1)}>Önceki</button>
      {gorunen.map((n, i) => (
        <span key={n}>
          {i > 0 && n - gorunen[i - 1] > 1 && <span aria-hidden="true">… </span>}
          <button type="button" aria-label={`Sayfa ${n}`} aria-current={n === sayfa ? 'page' : undefined} onClick={() => degistir(n)}>{n}</button>
        </span>
      ))}
      <button type="button" disabled={sayfa >= toplamSayfa} onClick={() => degistir(sayfa + 1)}>Sonraki</button>
    </nav>
  )
}
