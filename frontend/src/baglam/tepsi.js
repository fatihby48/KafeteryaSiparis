import { createContext, useContext } from 'react'

export const TepsiBaglami = createContext(null)
export const useTepsi = () => useContext(TepsiBaglami)

export const EN_COK_ADET = 10
export const EN_COK_URUN = 20
