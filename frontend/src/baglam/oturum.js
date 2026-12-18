import { createContext, useContext } from 'react'

export const OturumBaglami = createContext(null)
export const useOturum = () => useContext(OturumBaglami)
