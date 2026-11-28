import axios from 'axios'

// Instância do Axios apontando para a AwesomeAPI (gratuita, sem chave).
// Docs: https://docs.awesomeapi.com.br/api-de-moedas
export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: 10000,
})

const toMs = (iso) => Date.parse(/Z|[+-]\d\d:\d\d$/.test(iso) ? iso : `${iso}Z`)
/**
 * última cotação de várias moedas em relação ao Real.
 * GET /api/cotacoes?moedas=USD,EUR
 * @returns {Promise<Record<string, object>>} mapa { USD: {...}, EUR: {...} }
 */


export async function fetchLatestRates(codes) {
  const { data } = await api.get(`/cotacoes`, {params: {moedas: codes.join(',')}})

  // A resposta vem com chaves como "USDBRL"; normalizamos para "USD".
  return Object.fromEntries(
    data.map((c) => [c.moeda, { code: c.moeda, bid: c.valor, pctChange: c.variacao, timestamp: toMs(c.dataConsulta)},]),
  )
}

/**
 * Histórico de uma moeda em BRL.
 * GET /api/cotacoes/USD/BRL/historico?dias=15
 * @returns {Promise<{ timestamp: number, bid: number }[]>} do mais antigo ao mais recente
 */
export async function fetchDailyHistory(code, days = 15) {
  const { data } = await api.get(`/cotacoes/${code}/BRL/historico`, {params: { dias : days } })
  return data
    .map((c) => ({ timestamp: toMs(c.dataConsulta), bid: c.valor}))
}
