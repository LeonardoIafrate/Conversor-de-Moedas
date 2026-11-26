import { useEffect, useState } from 'react'
import { BASE } from '../data/currencies'
import { fetchDailyHistory } from '../services/api'

const DAYS = 15
const DAY_MS = 86_400_000
const dayKey = (ms) => new Date(ms).toISOString().slice(0, 10)

/** Mantém apenas o registro mais recente de cada dia. */
function dedupeByDay(series) {
  const byDay = new Map()
  series.forEach((p) => byDay.set(dayKey(p.timestamp), p))
  return [...byDay.values()]
}

/** Cotação mais próxima no tempo (até ~1,5 dia de distância), para alinhar séries
 *  de mercados com horários diferentes (ex.: câmbio x cripto, que opera 24/7). */
function nearest(series, timestamp) {
  let best = null
  for (const p of series) {
    const diff = Math.abs(p.timestamp - timestamp)
    if (diff <= DAY_MS * 1.5 && (!best || diff < best.diff)) best = { diff, bid: p.bid }
  }
  return best?.bid
}

/** Histórico dos últimos dias do par from→to (calculado via BRL). */
export function useHistory(from, to) {
  const pair = `${from}-${to}`
  // Guarda o par ao qual os pontos pertencem; "carregando" é derivado disso.
  const [state, setState] = useState({ pair: null, points: [] })

  useEffect(() => {
    let cancelled = false

    const get = (code) => (code === BASE ? Promise.resolve(null) : fetchDailyHistory(code, DAYS))

    Promise.all([get(from), get(to)])
      .then(([histFrom, histTo]) => {
        if (cancelled) return
        const reference = dedupeByDay(histFrom ?? histTo)
        const series = reference
          .map((p) => {
            const a = histFrom ? nearest(histFrom, p.timestamp) : 1
            const b = histTo ? nearest(histTo, p.timestamp) : 1
            return a && b ? { timestamp: p.timestamp, value: a / b } : null
          })
          .filter(Boolean)
        setState({ pair, points: series })
      })
      .catch(() => !cancelled && setState({ pair, points: [] }))

    return () => {
      cancelled = true
    }
  }, [from, to, pair])

  const loading = state.pair !== pair
  return { points: loading ? [] : state.points, loading }
}
