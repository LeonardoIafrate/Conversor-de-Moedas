import { useState } from 'react'
import CurrencySelect from './components/CurrencySelect'
import MarketList from './components/MarketList'
import Sparkline from './components/Sparkline'
import { findCurrency } from './data/currencies'
import { useHistory } from './hooks/useHistory'
import { crossChange, crossRate, useRates } from './hooks/useRates'
import { formatDateTime, formatMoney, formatPercent, formatRate, parseAmount } from './utils/format'
import './App.css'

const QUICK_AMOUNTS = [1, 10, 100, 1000]

export default function App() {
  const [amountText, setAmountText] = useState('100')
  const [from, setFrom] = useState('USD')
  const [to, setTo] = useState('BRL')
  const [spin, setSpin] = useState(false)

  const { rates, loading, error, updatedAt, refresh } = useRates()
  const history = useHistory(from, to)

  const amount = parseAmount(amountText)
  const rate = crossRate(rates, from, to)
  const result = amount * rate
  const change = crossChange(rates, from, to)
  const validAmount = Number.isFinite(amount) && amount >= 0

  const swap = () => {
    setFrom(to)
    setTo(from)
    setSpin((s) => !s)
  }

  const pickFrom = (code) => (code === to ? swap() : setFrom(code))
  const pickTo = (code) => (code === from ? swap() : setTo(code))

  return (
    <div className="page">
      <div className="glow glow-a" aria-hidden />
      <div className="glow glow-b" aria-hidden />

      <header className="header">
        <div className="brand">
          <img src="/favicon.svg" alt="" width="36" height="36" />
          <span>Câmbio</span>
        </div>
        <span className={`status ${error ? 'off' : 'on'}`}>
          <i /> {error ? 'Offline' : 'Cotações ao vivo'}
        </span>
      </header>

      <main className="layout">
        <section className="card converter" aria-labelledby="title">
          <h1 id="title">
            Converta moedas <span>em tempo real</span>
          </h1>
          <p className="subtitle">Cotações comerciais atualizadas a cada minuto pela AwesomeAPI.</p>

          <label className="amount">
            <span className="field-label">Valor</span>
            <div className="amount-box">
              <span className="amount-flag" aria-hidden>{findCurrency(from).flag}</span>
              <input
                inputMode="decimal"
                value={amountText}
                onChange={(e) => setAmountText(e.target.value.replace(/[^\d.,]/g, ''))}
                placeholder="0,00"
                aria-invalid={!validAmount}
              />
              <span className="amount-code">{from}</span>
            </div>
          </label>
          <div className="chips">
            {QUICK_AMOUNTS.map((v) => (
              <button key={v} type="button" onClick={() => setAmountText(String(v))}>
                {v.toLocaleString('pt-BR')}
              </button>
            ))}
          </div>

          <div className="pair">
            <CurrencySelect label="De" value={from} onChange={pickFrom} />
            <button
              type="button"
              className={`swap ${spin ? 'spin' : ''}`}
              onClick={swap}
              aria-label="Inverter moedas"
              title="Inverter moedas"
            >
              <svg viewBox="0 0 24 24" aria-hidden>
                <path
                  d="M7 4v14m0 0l-3-3m3 3l3-3M17 20V6m0 0l-3 3m3-3l3 3"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                />
              </svg>
            </button>
            <CurrencySelect label="Para" value={to} onChange={pickTo} />
          </div>

          <div className="result" aria-live="polite">
            {error && !rates ? (
              <div className="error">
                <p>{error}</p>
                <button type="button" onClick={refresh}>Tentar novamente</button>
              </div>
            ) : !rates ? (
              <>
                <div className="skeleton-text lg" />
                <div className="skeleton-text" />
              </>
            ) : (
              <>
                <span className="result-label">
                  {validAmount ? formatMoney(amount, from) : 'Valor inválido'} =
                </span>
                <output className="result-value">{validAmount ? formatMoney(result, to) : '—'}</output>
                <div className="result-meta">
                  <span>
                    1 {from} = <b>{formatRate(rate)}</b> {to}
                  </span>
                  <span>
                    1 {to} = <b>{formatRate(1 / rate)}</b> {from}
                  </span>
                  <span className={`badge ${change >= 0 ? 'pos' : 'neg'}`}>
                    {change >= 0 ? '▲' : '▼'} {formatPercent(change)} hoje
                  </span>
                </div>
              </>
            )}
          </div>

          <div className="chart-wrap">
            <div className="section-head">
              <h2>
                {from}/{to} · últimos 15 dias
              </h2>
            </div>
            <Sparkline points={history.points} loading={history.loading} />
          </div>

          <footer className="card-foot">
            <span>{updatedAt ? `Atualizado em ${formatDateTime(updatedAt)}` : 'Carregando cotações…'}</span>
            <button type="button" className="refresh" onClick={refresh} disabled={loading}>
              <svg viewBox="0 0 24 24" className={loading ? 'rotating' : ''} aria-hidden>
                <path
                  d="M20 11a8 8 0 10-2.3 5.7M20 4v7h-7"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="2"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                />
              </svg>
              Atualizar
            </button>
          </footer>
        </section>

        <aside className="card market-card" aria-labelledby="market-title">
          <div className="section-head">
            <h2 id="market-title">Mercado hoje</h2>
            <small>em BRL</small>
          </div>
          <MarketList
            rates={rates}
            onSelect={(code) => {
              setFrom(code)
              setTo('BRL')
            }}
          />
        </aside>
      </main>

      <p className="credits">
        Feito com React, Axios e{' '}
        <a href="https://docs.awesomeapi.com.br/api-de-moedas" target="_blank" rel="noreferrer">
          AwesomeAPI
        </a>
        . Valores apenas informativos.
      </p>
    </div>
  )
}
