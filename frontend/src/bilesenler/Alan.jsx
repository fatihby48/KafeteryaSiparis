import { useId } from 'react'

/** Etiketli form alanı; hata ve ipucu ekran okuyucuya alanla birlikte okunur. */
export default function Alan({ etiket, hata, ipucu, as: Oge = 'input', className = '', children, ...ozellikler }) {
  const id = useId()
  const aciklama = hata ?? ipucu
  return (
    <div className={`alan ${className}`}>
      <label htmlFor={id}>{etiket}</label>
      <Oge id={id} aria-invalid={hata ? true : undefined} aria-describedby={aciklama ? `${id}-a` : undefined} {...ozellikler}>
        {children}
      </Oge>
      {aciklama && <p id={`${id}-a`} className={hata ? 'alan__hata' : 'alan__ipucu'}>{aciklama}</p>}
    </div>
  )
}
