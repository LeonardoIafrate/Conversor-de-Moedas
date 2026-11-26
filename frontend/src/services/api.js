import axios from 'axios'

// Instância do Axios apontando para a AwesomeAPI (gratuita, sem chave).
// Docs: https://docs.awesomeapi.com.br/api-de-moedas
export const api = axios.create({
  baseURL: 'https://economia.awesomeapi.com.br/json',
  timeout: 10000,
})

/**
 * Busca a última cotação de várias moedas em relação ao Real.
 * Ex.: GET /last/USD-BRL,EUR-BRL
 * @param {string[]} codes códigos das moedas (sem o BRL)
 * @returns {Promise<Record<string, object>>} mapa { USD: {...}, EUR: {...} }
 */
export async function fetchLatestRates(codes) {
  const pairs = codes.map((code) => `${code}-BRL`).join(',')
  const { data } = await api.get(`/last/${pairs}`)

  // A resposta vem com chaves como "USDBRL"; normalizamos para "USD".
  return Object.fromEntries(
    Object.values(data).map((quote) => [
      quote.code,
      {
        code: quote.code,
        name: quote.name,
        bid: Number(quote.bid),
        ask: Number(quote.ask),
        high: Number(quote.high),
        low: Number(quote.low),
        pctChange: Number(quote.pctChange),
        timestamp: Number(quote.timestamp) * 1000,
      },
    ]),
  )
}

/**
 * Histórico diário de fechamento de uma moeda em relação ao Real.
 * Ex.: GET /daily/USD-BRL/15
 * @returns {Promise<{ timestamp: number, bid: number }[]>} do mais antigo ao mais recente
 */
export async function fetchDailyHistory(code, days = 15) {
  const { data } = await api.get(`/daily/${code}-BRL/${days}`)
  return data
    .map((item) => ({ timestamp: Number(item.timestamp) * 1000, bid: Number(item.bid) }))
    .reverse()
}
