import { findCurrency } from '../data/currencies'

const isCrypto = (code) => code === 'BTC' || code === 'ETH'

export function formatMoney(value, code) {
  if (!Number.isFinite(value)) return '—'
  const currency = findCurrency(code)
  const max = currency?.decimals ?? 2

  if (isCrypto(code)) {
    return `${new Intl.NumberFormat('pt-BR', { maximumFractionDigits: max }).format(value)} ${code}`
  }
  return new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: code,
    minimumFractionDigits: Math.min(2, max),
    maximumFractionDigits: max,
  }).format(value)
}

export function formatRate(value) {
  if (!Number.isFinite(value)) return '—'
  const digits = value >= 100 ? 2 : value >= 1 ? 4 : 6
  return new Intl.NumberFormat('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: value < 0.0001 ? 10 : digits,
  }).format(value)
}

export function formatPercent(value) {
  if (!Number.isFinite(value)) return '—'
  const sign = value > 0 ? '+' : ''
  return `${sign}${value.toLocaleString('pt-BR', { maximumFractionDigits: 2, minimumFractionDigits: 2 })}%`
}

export function formatDateTime(ms) {
  return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' }).format(ms)
}

export function formatShortDate(ms) {
  return new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit' }).format(ms)
}

/** Converte "1.234,56" ou "1234.56" em número. */
export function parseAmount(text) {
  const clean = String(text).trim().replace(/\s/g, '')
  if (!clean) return NaN
  const normalized = clean.includes(',') ? clean.replace(/\./g, '').replace(',', '.') : clean
  return Number(normalized)
}
