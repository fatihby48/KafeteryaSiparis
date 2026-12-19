export default function Bildirim({ tur = 'hata', children }) {
  if (!children) return null
  return <p className={`bildirim bildirim--${tur}`} role={tur === 'hata' ? 'alert' : 'status'}>{children}</p>
}
