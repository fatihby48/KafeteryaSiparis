import { Link } from 'react-router-dom'

export default function Bulunamadi() {
  return (
    <section className="bos">
      <h1>Sayfa bulunamadı</h1>
      <p>Adres değişmiş ya da yanlış yazılmış olabilir.</p>
      <Link to="/" className="dugme">Menüye dön</Link>
    </section>
  )
}
