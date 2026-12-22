import { DURUMLAR } from '../yardimci/bicim'

export default function Durum({ durum }) {
  return <span className={`durum durum--${durum}`}>{DURUMLAR[durum]}</span>
}
