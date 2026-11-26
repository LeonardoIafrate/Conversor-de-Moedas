import { useCallback, useEffect, useState } from 'react'
import { BASE, CURRENCIES } from '../data/currencies'
import { fetchLatestRates } from '../services/api'

const REFRESH_MS = 60_000
const CODES = CURRENCIES.map((c) => c.code).filter((code) => code !== BASE)

/** Busca todas as cotações em uma única requisição e atualiza a cada minuto. */
export function useRates() {
  const [rates, setRates] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)
  const [updatedAt, setUpdatedAt] = useState(null)

  const load = useCallback(async () => {
    try {
      const data = await fetchLatestRates(CODES)
      setRates(data)
      setUpdatedAt(Date.now())
      setError(null)
    } catch (err) {
      const status = err.response?.status
      setError(
        status === 429
          ? 'Muitas requisições. Aguarde alguns segundos e tente novamente.'
          : 'Não foi possível carregar as cotações. Verifique sua conexão.',
      )
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    load()
    const id = setInterval(load, REFRESH_MS)
    return () => clearInterval(id)
  }, [load])

  const refresh = useCallback(() => {
    setLoading(true)
    load()
  }, [load])

  return { rates, loading, error, updatedAt, refresh }
}

/** Valor de 1 unidade da moeda em BRL (o próprio BRL vale 1). */
export const toBRL = (rates, code) => (code === BASE ? 1 : rates?.[code]?.bid)

/** Variação diária (%) de uma moeda frente ao BRL. */
const dailyChange = (rates, code) => (code === BASE ? 0 : rates?.[code]?.pctChange ?? 0)

/** Taxa cruzada: quanto 1 `from` vale em `to`, usando o BRL como ponte. */
export function crossRate(rates, from, to) {
  const a = toBRL(rates, from)
  const b = toBRL(rates, to)
  if (!a || !b) return NaN
  return a / b
}

/** Variação diária aproximada do par cruzado. */
export function crossChange(rates, from, to) {
  const pf = dailyChange(rates, from) / 100
  const pt = dailyChange(rates, to) / 100
  return ((1 + pf) / (1 + pt) - 1) * 100
}
